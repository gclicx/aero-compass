# Configurable Aero accents

This project recipe applies the guide's advice on color and recognition (pp. 625–634). The stop ratios, example colors and code are implementation choices.

## Set up the palette

1. Keep a default accent and optional user preference in one theme object. Accept an RGB value from configuration, a color picker or a supplied design value. Fall back to the default on invalid input. Keep the saved preference separate from a temporary accent driven by application state.
2. Derive the gradient stops from the effective accent. Reuse the brush on a small command or status strip and keep content panes neutral. Preserve the control's normal focus, selection and pressed states. Keep text readable over every stop, even with a very light or dark user accent.
3. Give the app one way to apply the effective accent. Call it when loading preferences, changing the color or changing the relevant state. Return to the saved accent when the temporary state ends. Use a visible label or symbol for status and honor system high contrast.

| State | Effective accent | Other feedback |
| --- | --- | --- |
| Ready | User preference or the default | Ready |
| Running | User preference or the default | Progress and current activity |
| Complete | Optional temporary green | Completed count or result |
| Failed | Optional warning accent | Actual error and next action |

Use the application's existing UI thread or state update mechanism. For overlapping jobs, apply state from the active job and discard late updates from older ones. A failed operation must never mark a newer one as complete.

## WebView and CSS

Put the tokens in the shared stylesheet and write the effective color to the app root. Keep the HTML controls and their focus indicators.

```css
.aero-surface {
  --aero-accent: #3279b6;
  --aero-light: color-mix(in srgb, white 91%, var(--aero-accent));
  --aero-mid: color-mix(in srgb, white 82%, var(--aero-accent));
  --aero-shade: color-mix(in srgb, white 71%, var(--aero-accent));
}
.aero-command-strip {
  background: linear-gradient(var(--aero-light), var(--aero-mid) 48%,
                              var(--aero-shade) 51%, var(--aero-mid));
  color: #17212b;
}
@media (forced-colors: active) {
  .aero-command-strip { background: Canvas; color: CanvasText; }
}
```

```js
function setAeroAccent(root, rgb) {
  if (/^#[0-9a-f]{6}$/i.test(rgb)) {
    root.style.setProperty("--aero-accent", rgb);
  } else {
    root.style.removeProperty("--aero-accent");
  }
}
```

In a Rust WebView app, send the new accent in the same serialized state message used for the status label and update it from the receiver. Keep the CSS in one place. For runtimes without CSS color mixing, compute the same stops in the theme layer and write each derived token there.

## WPF

Use a shared resource key such as `AeroAccentBrush` and reference it with `DynamicResource`. A theme setter replaces the resource with a `LinearGradientBrush` derived from the effective color. Feed it from preference or state changes. When high contrast is active, use a dynamic system brush. The bundled [converter](../assets/converter/Converter.cs) and its [XAML](../assets/converter/Converter.xaml) demonstrate this on a status strip.
