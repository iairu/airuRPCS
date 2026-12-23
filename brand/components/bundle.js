/* @ds-bundle: {"format":4,"namespace":"Richcord","components":[{"name":"Button"},{"name":"StatusDot"},{"name":"PresenceCard"},{"name":"Toggle"}]} */
(function () {
  var h = window.React.createElement;
  function cx() { return Array.prototype.filter.call(arguments, Boolean).join(' '); }

  function Button(p) {
    var variant = p.variant || 'primary', size = p.size || 'md';
    var rest = Object.assign({}, p); delete rest.variant; delete rest.size; delete rest.className;
    return h('button', Object.assign({ type: 'button' }, rest, {
      className: cx('rc-btn', 'rc-btn-' + variant, 'rc-btn-' + size, p.className)
    }), p.children);
  }

  var LABELS = { online: 'Online', idle: 'Idle', dnd: 'Do not disturb', offline: 'Offline' };
  function StatusDot(p) {
    var status = p.status || 'online', size = p.size || 12;
    return h('span', {
      className: 'rc-dot rc-dot-' + status, role: 'img',
      'aria-label': p.label || LABELS[status],
      style: { width: size, height: size, borderWidth: Math.max(2, Math.round(size / 4)) }
    });
  }

  function PresenceCard(p) {
    var heading = p.heading || 'Playing a game';
    var art = p.largeImage
      ? h('img', { className: 'rc-pc-large', src: p.largeImage, alt: '' })
      : h('div', { className: 'rc-pc-large rc-pc-large-empty', 'aria-hidden': 'true' }, (p.title || '?').charAt(0));
    return h('article', { className: cx('rc-pc', p.selected && 'rc-pc-selected', p.muted && 'rc-pc-muted') },
      h('div', { className: 'rc-pc-head eyebrow' }, heading),
      h('div', { className: 'rc-pc-body' },
        h('div', { className: 'rc-pc-art' }, art,
          p.smallImage ? h('img', { className: 'rc-pc-small', src: p.smallImage, alt: '' }) : null),
        h('div', { className: 'rc-pc-text' },
          h('div', { className: 'rc-pc-title' }, p.title),
          p.details ? h('div', { className: 'rc-pc-line' }, p.details) : null,
          p.state ? h('div', { className: 'rc-pc-line' }, p.state) : null,
          p.elapsed ? h('div', { className: 'rc-pc-time' }, p.elapsed + ' elapsed') : null)));
  }

  function Toggle(p) {
    var on = !!p.checked;
    return h('label', { className: cx('rc-toggle', on && 'rc-toggle-on', p.disabled && 'rc-toggle-disabled') },
      h('span', { className: 'rc-toggle-label' }, p.label, p.showState === false ? null : h('span', { className: 'rc-toggle-state' }, ': ' + (on ? 'On' : 'Off'))),
      h('input', {
        type: 'checkbox', role: 'switch', checked: on, disabled: p.disabled,
        onChange: function (e) { if (p.onChange) p.onChange(e.target.checked); }
      }),
      h('span', { className: 'rc-toggle-track', 'aria-hidden': 'true' }, h('span', { className: 'rc-toggle-thumb' })));
  }

  window.Richcord = Object.assign(window.Richcord || {}, { Button: Button, StatusDot: StatusDot, PresenceCard: PresenceCard, Toggle: Toggle });
})();
