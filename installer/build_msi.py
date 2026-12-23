#!/usr/bin/env python3
"""Builds the Richcord MSI installer (per-user, %LOCALAPPDATA%\\Richcord):
requires msitools (wixl, msibuild); runs on Linux. Uses wixl for the base package, then
msibuild to add a full wizard UI (Welcome, License, Install folder + Browse,
Ready/Install, Progress, Finish, Cancel, Maintenance/Remove, error screens)."""
import argparse, os, re, subprocess, tempfile, uuid

_here = os.path.dirname(os.path.abspath(__file__))
_ap = argparse.ArgumentParser(description=__doc__)
_ap.add_argument('--publish', required=True, help='dotnet publish output folder')
_ap.add_argument('--out', required=True, help='MSI file to write')
_ap.add_argument('--version', required=True, help='product version, e.g. 1.4.8')
_ap.add_argument('--license', default=os.path.join(_here, '..', 'LICENSE'))
_args = _ap.parse_args()

S = tempfile.mkdtemp(prefix='richcord-msi-')   # scratch: .wxs and .idt files
P = os.path.abspath(_args.publish)
MSI = os.path.abspath(_args.out)
NAME = 'Richcord'
VERSION = _args.version
LICENSE = _args.license
ns = uuid.UUID('5d1c0e3e-7a52-4f6e-9a51-1f0c6b8e2a11')

# ---------------------------------------------------------------- base (wixl)
files = sorted(f for f in os.listdir(P) if os.path.isfile(os.path.join(P, f)))
langs = sorted(os.listdir(os.path.join(P, 'Languages')))
comps, refs, exe_id = [], [], None
def comp(rel, i):
    g = str(uuid.uuid5(ns, rel)).upper()
    return (f'          <Component Id="c{i}" Guid="{g}">\n'
            f'            <RegistryValue Root="HKCU" Key="Software\\Richcord\\Files" Name="{rel.replace(os.sep, "_")}" Type="integer" Value="1" KeyPath="yes"/>\n'
            f'            <File Id="f{i}" Source="{os.path.join(P, rel)}"/>\n          </Component>')
i = 0
top = []
for f in files:
    top.append(comp(f, i)); refs.append(i)
    if f == 'Richcord.exe': exe_id = f'f{i}'
    i += 1
lang = []
for f in langs:
    lang.append(comp(os.path.join('Languages', f), i)); refs.append(i); i += 1
assert exe_id
nl = '\n'
wxs = f'''<?xml version="1.0" encoding="utf-8"?>
<Wix xmlns="http://schemas.microsoft.com/wix/2006/wi">
  <Product Id="*" Name="{NAME}" Language="1033" Version="{VERSION}"
           Manufacturer="Richcord" UpgradeCode="8E0C1C9A-3F5B-4C51-9C1E-4A7B2D6E9F10">
    <Package InstallerVersion="500" Compressed="yes" InstallScope="perUser"
             Description="{NAME} - Rich presence for Discord" Comments="Based on Richcord by geetcr4ck (Apache-2.0)"/>
    <Property Id="ALLUSERS" Value="2"/>
    <Property Id="MSIINSTALLPERUSER" Value="1"/>
    <Property Id="ARPPRODUCTICON" Value="AppIcon"/>
    <Property Id="ARPNOMODIFY" Value="1"/>
    <Property Id="ARPNOREPAIR" Value="1"/>
    <Icon Id="AppIcon" SourceFile="{P}/rpicon.ico"/>
    <MajorUpgrade AllowSameVersionUpgrades="yes" DowngradeErrorMessage="A newer version of {NAME} is already installed."/>
    <Media Id="1" Cabinet="app.cab" EmbedCab="yes"/>
    <Directory Id="TARGETDIR" Name="SourceDir">
      <Directory Id="LocalAppDataFolder">
        <Directory Id="INSTALLDIR" Name="Richcord">
{nl.join(top)}
          <Directory Id="LANGDIR" Name="Languages">
{nl.join(lang)}
          </Directory>
        </Directory>
      </Directory>
      <Directory Id="ProgramMenuFolder">
        <Component Id="cShortcut" Guid="{str(uuid.uuid5(ns, 'shortcut')).upper()}">
          <Shortcut Id="StartMenuShortcut" Name="{NAME}" Description="Rich presence for Discord"
                    Target="[INSTALLDIR]Richcord.exe" WorkingDirectory="INSTALLDIR" Icon="AppIcon"/>
          <RegistryValue Root="HKCU" Key="Software\\Richcord\\Files" Name="shortcut" Type="integer" Value="1" KeyPath="yes"/>
        </Component>
      </Directory>
    </Directory>
    <Feature Id="Main" Title="{NAME}" Level="1">
{nl.join(f'      <ComponentRef Id="c{r}"/>' for r in refs)}
      <ComponentRef Id="cShortcut"/>
    </Feature>
  </Product>
</Wix>
'''
open(f'{S}/Richcord.wxs', 'w').write(wxs)
if os.path.exists(MSI): os.remove(MSI)
subprocess.run(['wixl', '-a', 'x64', f'{S}/Richcord.wxs', '-o', MSI], check=True,
               stderr=subprocess.DEVNULL)

# ---------------------------------------------------------------- UI tables
W, H = 370, 270
dialogs, controls, events, conds, mappings = [], [], [], [], []

def rtf_license():
    txt = open(LICENSE, encoding='utf-8').read().replace('\t', '    ')
    txt = txt.replace('\\', '\\\\').replace('{', '\\{').replace('}', '\\}')
    txt = ''.join(c if ord(c) < 128 else '?' for c in txt)
    paras = txt.split('\n')
    body = '\\par '.join(p.strip() for p in paras)
    return '{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0 Segoe UI;}}\\f0\\fs16 ' + body + '}'

class Dlg:
    def __init__(self, name, title, modal=True):
        self.name, self.title, self.modal = name, title, modal
        self.ctrls = []          # (name, type, x, y, w, h, attr, prop, text, focusable)
        self.default = self.cancel = None
        self.first = None
    def add(self, name, typ, x, y, w, h, attr, prop='', text='', focus=None):
        if focus is None:
            focus = typ in ('PushButton', 'CheckBox', 'Edit', 'PathEdit', 'ScrollableText',
                            'DirectoryList', 'DirectoryCombo')
        self.ctrls.append((name, typ, x, y, w, h, attr, prop, text, focus)); return self
    def ev(self, ctrl, event, arg, cond='1', order=1):
        events.append((self.name, ctrl, event, arg, cond, order)); return self
    def cond(self, ctrl, action, condition):
        conds.append((self.name, ctrl, action, condition)); return self
    def map(self, ctrl, event, attribute):
        mappings.append((self.name, ctrl, event, attribute)); return self
    def done(self):
        foc = [c[0] for c in self.ctrls if c[9]]
        nxt = {foc[k]: foc[(k + 1) % len(foc)] for k in range(len(foc))} if foc else {}
        for c in self.ctrls:
            controls.append((self.name,) + c[:9] + (nxt.get(c[0], ''),))
        dialogs.append((self.name, 50, 50, W, H, 3 if self.modal else 1, self.title,
                        self.first or (foc[0] if foc else self.ctrls[0][0]), self.default or '', self.cancel or ''))
        return self

TXT = 0x30003          # visible | enabled | transparent | noprefix
BTN = 3
TITLE = f'[ProductName] Setup'

def chrome(d, heading, sub, back=None, nxt=None, nxt_label='&Next >', cancel=True):
    d.add('BannerBg', 'Text', 0, 0, W, 44, 0x3, '', '', False)
    d.add('Heading', 'Text', 15, 8, 330, 15, TXT, '', '{\\DlgTitle}' + heading)
    d.add('Sub', 'Text', 25, 24, 320, 15, TXT, '', sub)
    d.add('BannerLine', 'Line', 0, 44, W, 0, 1)
    d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
    if back:
        d.add('Back', 'PushButton', 156, 243, 56, 17, BTN, '', '< &Back')
        d.ev('Back', 'NewDialog', back)
    if nxt is not None:
        d.add('Next', 'PushButton', 220, 243, 56, 17, BTN, '', nxt_label)
        d.default = 'Next'
    if cancel:
        d.add('Cancel', 'PushButton', 296, 243, 56, 17, BTN, '', 'Cancel')
        d.ev('Cancel', 'SpawnDialog', 'CancelDlg')
        d.cancel = 'Cancel'

# Welcome
d = Dlg('WelcomeDlg', TITLE)
d.add('Big', 'Text', 20, 30, 330, 40, TXT, '', '{\\DlgBig}Welcome to the [ProductName] Setup Wizard')
d.add('Desc', 'Text', 20, 80, 330, 120, TXT, '',
      'This wizard installs [ProductName] [ProductVersion]: rich presence for Discord, shown automatically for the apps you use.'
      '\r\n\r\nNo administrator rights are needed: it installs for your Windows account only.'
      '\r\n\r\nClick Next to continue or Cancel to exit Setup.')
d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
d.add('Next', 'PushButton', 220, 243, 56, 17, BTN, '', '&Next >')
d.add('Cancel', 'PushButton', 296, 243, 56, 17, BTN, '', 'Cancel')
d.ev('Next', 'NewDialog', 'LicenseDlg').ev('Cancel', 'SpawnDialog', 'CancelDlg')
d.default, d.cancel = 'Next', 'Cancel'
d.done()

# License
d = Dlg('LicenseDlg', TITLE)
chrome(d, 'License Agreement', 'Please read the following license agreement carefully.', back='WelcomeDlg', nxt=True)
d.add('LicenseText', 'ScrollableText', 20, 52, 330, 150, 7, '', rtf_license())
d.add('Accept', 'CheckBox', 20, 210, 330, 15, 3, 'LicenseAccepted', 'I &accept the terms in the License Agreement')
d.ev('Next', 'NewDialog', 'InstallDirDlg', 'LicenseAccepted = "1"')
d.cond('Next', 'Disable', 'LicenseAccepted <> "1"').cond('Next', 'Enable', 'LicenseAccepted = "1"')
d.first = 'LicenseText'
d.done()

# Install folder
d = Dlg('InstallDirDlg', TITLE)
chrome(d, 'Destination Folder', 'Choose where to install [ProductName].', back='LicenseDlg', nxt=True)
d.add('FolderLabel', 'Text', 20, 60, 330, 15, TXT, '', 'Install [ProductName] to:')
d.add('Folder', 'PathEdit', 20, 78, 260, 18, 15, 'WIXUI_INSTALLDIR')
d.add('Browse', 'PushButton', 290, 78, 60, 18, BTN, '', '&Browse...')
d.add('Hint', 'Text', 20, 110, 330, 60, TXT, '',
      'The default folder is recommended. Pick a folder your account can write to without '
      'administrator rights (not Program Files), so the app can update its app list and texts.')
d.ev('Browse', '[_BrowseProperty]', '[WIXUI_INSTALLDIR]', '1', 1)
d.ev('Browse', 'SpawnDialog', 'BrowseDlg', '1', 2)
d.ev('Next', 'SetTargetPath', '[WIXUI_INSTALLDIR]', '1', 1)
d.ev('Next', 'NewDialog', 'ReadyDlg', '1', 2)
d.done()

# Browse
d = Dlg('BrowseDlg', TITLE)
d.add('Heading', 'Text', 15, 8, 330, 15, TXT, '', '{\\DlgTitle}Change destination folder')
d.add('BannerLine', 'Line', 0, 44, W, 0, 1)
d.add('LookIn', 'Text', 20, 56, 50, 12, TXT, '', '&Look in:')
d.add('Combo', 'DirectoryCombo', 70, 54, 220, 80, 393227, '_BrowseProperty')
d.add('Up', 'PushButton', 298, 54, 22, 17, BTN, '', 'Up')
d.add('NewFolder', 'PushButton', 324, 54, 30, 17, BTN, '', 'New')
d.add('List', 'DirectoryList', 20, 78, 334, 110, 15, '_BrowseProperty')
d.add('PathLabel', 'Text', 20, 196, 60, 12, TXT, '', '&Folder name:')
d.add('Path', 'PathEdit', 80, 194, 274, 18, 15, '_BrowseProperty')
d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
d.add('OK', 'PushButton', 220, 243, 56, 17, BTN, '', 'OK')
d.add('Cancel', 'PushButton', 296, 243, 56, 17, BTN, '', 'Cancel')
d.ev('Up', 'DirectoryListUp', '0').ev('NewFolder', 'DirectoryListNew', '0')
d.ev('OK', 'SetTargetPath', '[_BrowseProperty]', '1', 1).ev('OK', 'EndDialog', 'Return', '1', 2)
d.ev('Cancel', 'Reset', '0', '1', 1).ev('Cancel', 'EndDialog', 'Return', '1', 2)
d.default, d.cancel = 'OK', 'Cancel'
d.done()

# Ready
d = Dlg('ReadyDlg', TITLE)
chrome(d, 'Ready to Install', 'Setup is ready to install [ProductName].', back='InstallDirDlg', nxt=True,
       nxt_label='&Install')
d.add('Desc', 'Text', 20, 60, 330, 80, TXT, '',
      'Click Install to begin the installation.\r\n\r\nDestination folder:\r\n[INSTALLDIR]'
      '\r\n\r\nClick Back to review or change any settings, or Cancel to exit.')
d.ev('Next', 'EndDialog', 'Return')
d.done()

# Progress (modeless)
d = Dlg('ProgressDlg', TITLE, modal=False)
d.add('BannerBg', 'Text', 0, 0, W, 44, 0x3, '', '', False)
d.add('Heading', 'Text', 15, 8, 330, 15, TXT, '', '{\\DlgTitle}Installing [ProductName]')
d.add('Sub', 'Text', 25, 24, 320, 15, TXT, '', 'Please wait while Setup installs [ProductName].')
d.add('BannerLine', 'Line', 0, 44, W, 0, 1)
d.add('Action', 'Text', 20, 70, 330, 15, 3, '', '')
d.add('Bar', 'ProgressBar', 20, 92, 330, 12, 65537, '', 'Progress')
d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
d.add('Cancel', 'PushButton', 296, 243, 56, 17, BTN, '', 'Cancel')
d.ev('Cancel', 'SpawnDialog', 'CancelDlg')
d.map('Action', 'ActionText', 'Text').map('Bar', 'SetProgress', 'Progress')
d.cancel = 'Cancel'
d.done()

# Finish
def end_dlg(name, big, text, launch=False):
    d = Dlg(name, TITLE)
    d.add('Big', 'Text', 20, 30, 330, 40, TXT, '', '{\\DlgBig}' + big)
    d.add('Desc', 'Text', 20, 80, 330, 80, TXT, '', text)
    if launch:
        d.add('Launch', 'CheckBox', 20, 170, 330, 15, 3, 'LAUNCHAPP', '&Launch [ProductName] now')
        d.cond('Launch', 'Hide', 'Installed').cond('Launch', 'Show', 'NOT Installed')
    d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
    d.add('Finish', 'PushButton', 296, 243, 56, 17, BTN, '', '&Finish')
    if launch:
        d.ev('Finish', 'DoAction', 'LaunchApp', 'LAUNCHAPP = "1" AND NOT Installed', 1)
    d.ev('Finish', 'EndDialog', 'Return' if launch else 'Exit', '1', 2)
    d.default = d.cancel = 'Finish'
    d.first = 'Finish'
    d.done()

end_dlg('ExitDialog', 'Completed the [ProductName] Setup Wizard',
        'Click Finish to exit the Setup Wizard.\r\n\r\nOn first launch [ProductName] scans your PC and opens the '
        'Presence Studio. Later you can find it in the system tray.', launch=True)
end_dlg('UserExit', '[ProductName] Setup was interrupted',
        'Your system has not been modified. To install later, run this installer again.\r\n\r\nClick Finish to exit.')
end_dlg('FatalError', '[ProductName] Setup ended prematurely',
        'Setup ended because of an error. Your system has not been modified.\r\n\r\nClick Finish to exit.')

# Cancel confirm
d = Dlg('CancelDlg', TITLE)
d.add('Q', 'Text', 20, 100, 330, 30, TXT, '', 'Are you sure you want to cancel [ProductName] installation?')
d.add('Yes', 'PushButton', 220, 243, 56, 17, BTN, '', '&Yes')
d.add('No', 'PushButton', 296, 243, 56, 17, BTN, '', '&No')
d.ev('Yes', 'EndDialog', 'Exit').ev('No', 'EndDialog', 'Return')
d.default, d.cancel = 'No', 'No'
d.done()

# Maintenance (already installed)
d = Dlg('MaintenanceDlg', TITLE)
d.add('Big', 'Text', 20, 30, 330, 40, TXT, '', '{\\DlgBig}[ProductName] is already installed')
d.add('Desc', 'Text', 20, 80, 330, 60, TXT, '',
      'Click Remove to uninstall [ProductName] from this computer, or Cancel to exit.\r\n\r\n'
      'Your settings in %LOCALAPPDATA%\\Richcord are kept.')
d.add('BottomLine', 'Line', 0, 234, W, 0, 1)
d.add('Remove', 'PushButton', 220, 243, 56, 17, BTN, '', '&Remove')
d.add('Cancel', 'PushButton', 296, 243, 56, 17, BTN, '', 'Cancel')
d.ev('Remove', 'Remove', 'ALL', '1', 1).ev('Remove', 'EndDialog', 'Return', '1', 2)
d.ev('Cancel', 'SpawnDialog', 'CancelDlg')
d.default, d.cancel = 'Remove', 'Cancel'
d.done()

# ---------------------------------------------------------------- write IDTs
def esc(v):
    v = '' if v is None else str(v)
    return v.replace('\t', ' ').replace('\r', '\x11').replace('\n', '\x19')

def idt(name, cols, types, keys, rows):
    path = f'{S}/idt/{name}.idt'
    os.makedirs(f'{S}/idt', exist_ok=True)
    with open(path, 'w', encoding='cp1252', newline='') as f:
        f.write('\t'.join(cols) + '\r\n' + '\t'.join(types) + '\r\n' + '\t'.join([name] + keys) + '\r\n')
        for r in rows: f.write('\t'.join(esc(x) for x in r) + '\r\n')
    return path

paths = [
    idt('Dialog', ['Dialog', 'HCentering', 'VCentering', 'Width', 'Height', 'Attributes', 'Title',
                   'Control_First', 'Control_Default', 'Control_Cancel'],
        ['s72', 'i2', 'i2', 'i2', 'i2', 'I4', 'L128', 's50', 'S50', 'S50'], ['Dialog'], dialogs),
    idt('Control', ['Dialog_', 'Control', 'Type', 'X', 'Y', 'Width', 'Height', 'Attributes', 'Property',
                    'Text', 'Control_Next', 'Help'],
        ['s72', 's50', 's20', 'i2', 'i2', 'i2', 'i2', 'I4', 'S72', 'L0', 'S50', 'L50'], ['Dialog_', 'Control'],
        [c + ('',) for c in controls]),
    idt('ControlEvent', ['Dialog_', 'Control_', 'Event', 'Argument', 'Condition', 'Ordering'],
        ['s72', 's50', 's50', 's255', 'S255', 'I2'],
        ['Dialog_', 'Control_', 'Event', 'Argument', 'Condition'], events),
    idt('ControlCondition', ['Dialog_', 'Control_', 'Action', 'Condition'],
        ['s72', 's50', 's50', 's255'], ['Dialog_', 'Control_', 'Action', 'Condition'], conds),
    idt('EventMapping', ['Dialog_', 'Control_', 'Event', 'Attribute'],
        ['s72', 's50', 's50', 's50'], ['Dialog_', 'Control_', 'Event'], mappings),
    idt('TextStyle', ['TextStyle', 'FaceName', 'Size', 'Color', 'StyleBits'],
        ['s72', 's32', 'i2', 'I4', 'I2'], ['TextStyle'],
        [('DlgFont8', 'Segoe UI', 9, '', ''), ('DlgTitle', 'Segoe UI', 11, '', 1),
         ('DlgBig', 'Segoe UI', 14, '', 1)]),
    idt('CheckBox', ['Property', 'Value'], ['s72', 'S64'], ['Property'],
        [('LicenseAccepted', '1'), ('LAUNCHAPP', '1')]),
]
args = ['msibuild', MSI]
for p in paths: args += ['-i', p]
subprocess.run(args, check=True)

sql = [
    "INSERT INTO `Property` (`Property`, `Value`) VALUES ('DefaultUIFont', 'DlgFont8')",
    "INSERT INTO `Property` (`Property`, `Value`) VALUES ('WIXUI_INSTALLDIR', 'INSTALLDIR')",
    "INSERT INTO `Property` (`Property`, `Value`) VALUES ('LAUNCHAPP', '1')",
    f"INSERT INTO `CustomAction` (`Action`, `Type`, `Source`, `Target`) VALUES ('LaunchApp', 210, '{exe_id}', '')",
    # Close a running Richcord before files are replaced/removed, so an upgrade
    # over an existing install never hits "files in use" (taskkill; errors such
    # as "not running" are ignored: type 50 + 64).
    "INSERT INTO `CustomAction` (`Action`, `Type`, `Source`, `Target`) VALUES ('SetTaskkillPath', 51, 'TASKKILL_EXE', '[SystemFolder]taskkill.exe')",
    "INSERT INTO `CustomAction` (`Action`, `Type`, `Source`, `Target`) VALUES ('CloseRunningApp', 114, 'TASKKILL_EXE', '/F /IM Richcord.exe /IM geetRPCS.exe')",
    "INSERT INTO `InstallExecuteSequence` (`Action`, `Sequence`) VALUES ('SetTaskkillPath', 1397)",
    "INSERT INTO `InstallExecuteSequence` (`Action`, `Sequence`) VALUES ('CloseRunningApp', 1398)",
    "INSERT INTO `InstallUISequence` (`Action`, `Condition`, `Sequence`) VALUES ('WelcomeDlg', 'NOT Installed', 1297)",
    "INSERT INTO `InstallUISequence` (`Action`, `Condition`, `Sequence`) VALUES ('MaintenanceDlg', 'Installed AND NOT RESUME AND NOT Preselected', 1298)",
    "INSERT INTO `InstallUISequence` (`Action`, `Sequence`) VALUES ('ProgressDlg', 1299)",
    "INSERT INTO `InstallUISequence` (`Action`, `Sequence`) VALUES ('ExitDialog', -1)",
    "INSERT INTO `InstallUISequence` (`Action`, `Sequence`) VALUES ('UserExit', -2)",
    "INSERT INTO `InstallUISequence` (`Action`, `Sequence`) VALUES ('FatalError', -3)",
]
for q in sql:
    subprocess.run(['msibuild', MSI, '-q', q], check=True)
print('built', MSI, 'dialogs', len(dialogs), 'controls', len(controls), 'events', len(events))
