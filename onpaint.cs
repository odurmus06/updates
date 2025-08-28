protected override void OnPaint(PaintEventArgs pevent)
{
    var g = pevent.Graphics;
    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

    // Arka planı kullanıcının verdiği BackColor ile temizle
    g.Clear(this.BackColor);

    // Arka plan fırçası - sadece this.BackColor kullan
    SolidBrush backBrush = new SolidBrush(this.BackColor);

    // backColor çizimi (focus, hover, disabled fark etmeksizin tek renk)
    g.FillRectangle(
        new SolidBrush(this.BackColor),
        ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, LINE_Y);

    // baseTextBox arka planı da özelleştirilen renk
    baseTextBox.BackColor = this.BackColor;

    // Leading Icon
    if (LeadingIcon != null)
    {
        if (_errorState)
            g.FillRectangle(iconsErrorBrushes["_leadingIcon"], _leadingIconBounds);
        else
            g.FillRectangle(iconsBrushes["_leadingIcon"], _leadingIconBounds);
    }

    // Trailing Icon
    if (TrailingIcon != null)
    {
        if (_errorState)
            g.FillRectangle(iconsErrorBrushes["_trailingIcon"], _trailingIconBounds);
        else
            g.FillRectangle(iconsBrushes["_trailingIcon"], _trailingIconBounds);
    }

    // HintText
    bool userTextPresent = !String.IsNullOrEmpty(Text);
    Rectangle helperTextRect = new Rectangle(LEFT_PADDING - _prefix_padding, LINE_Y + ACTIVATION_INDICATOR_HEIGHT, Width - (LEFT_PADDING - _prefix_padding) - _right_padding, HELPER_TEXT_HEIGHT);
    Rectangle hintRect = new Rectangle(_left_padding - _prefix_padding, HINT_TEXT_SMALL_Y, Width - (_left_padding - _prefix_padding) - _right_padding, HINT_TEXT_SMALL_SIZE);
    int hintTextSize = 12;

    // bottom line base
    g.FillRectangle(SkinManager.DividersAlternativeBrush, 0, LINE_Y, Width, 1);

    if (ReadOnly == false || (ReadOnly && AnimateReadOnly))
    {
        if (!_animationManager.IsAnimating())
        {
            // bottom line
            if (isFocused)
            {
                g.FillRectangle(_errorState ? SkinManager.BackgroundHoverRedBrush : isFocused ? UseAccent ? SkinManager.ColorScheme.AccentBrush : SkinManager.ColorScheme.PrimaryBrush : SkinManager.DividersBrush, 0, LINE_Y, Width, isFocused ? 2 : 1);
            }
        }
        else
        {
            // Animate focus
            double animationProgress = _animationManager.GetProgress();
            int LineAnimationWidth = (int)(Width * animationProgress);
            int LineAnimationX = (Width / 2) - (LineAnimationWidth / 2);
            g.FillRectangle(UseAccent ? SkinManager.ColorScheme.AccentBrush : SkinManager.ColorScheme.PrimaryBrush, LineAnimationX, LINE_Y, LineAnimationWidth, 2);
        }
    }

    // Prefix
    if (_prefixsuffix == PrefixSuffixTypes.Prefix && _prefixsuffixText != null && _prefixsuffixText.Length > 0 && (isFocused || userTextPresent || !hasHint))
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            Rectangle prefixRect = new Rectangle(
                _left_padding - _prefix_padding,
                hasHint && UseTallSize ? (hintRect.Y + hintRect.Height) - 2 : ClientRectangle.Y,
                _prefix_padding,
                hasHint && UseTallSize ? LINE_Y - (hintRect.Y + hintRect.Height) : LINE_Y);

            NativeText.DrawTransparentText(
                _prefixsuffixText,
                SkinManager.getLogFontByType(MaterialSkinManager.fontType.Subtitle1),
                Enabled ? SkinManager.TextMediumEmphasisColor : SkinManager.TextDisabledOrHintColor,
                prefixRect.Location,
                prefixRect.Size,
                NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }

    // Suffix
    if (_prefixsuffix == PrefixSuffixTypes.Suffix && _prefixsuffixText != null && _prefixsuffixText.Length > 0 && (isFocused || userTextPresent || !hasHint))
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            Rectangle suffixRect = new Rectangle(
                Width - _right_padding,
                hasHint && UseTallSize ? (hintRect.Y + hintRect.Height) - 2 : ClientRectangle.Y,
                _suffix_padding,
                hasHint && UseTallSize ? LINE_Y - (hintRect.Y + hintRect.Height) : LINE_Y);

            NativeText.DrawTransparentText(
                _prefixsuffixText,
                SkinManager.getLogFontByType(MaterialSkinManager.fontType.Subtitle1),
                Enabled ? SkinManager.TextMediumEmphasisColor : SkinManager.TextDisabledOrHintColor,
                suffixRect.Location,
                suffixRect.Size,
                NativeTextRenderer.TextAlignFlags.Right | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }

    // Hint Text
    if (hasHint && UseTallSize && (isFocused || userTextPresent))
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            NativeText.DrawTransparentText(
                Hint,
                SkinManager.getTextBoxFontBySize(hintTextSize),
                Enabled ?
                    !_errorState || (!userTextPresent && !isFocused) ?
                        isFocused ?
                            UseAccent ?
                                SkinManager.ColorScheme.AccentColor :
                                SkinManager.ColorScheme.PrimaryColor :
                            SkinManager.TextMediumEmphasisColor :
                        SkinManager.BackgroundHoverRedColor :
                    SkinManager.TextDisabledOrHintColor,
                hintRect.Location,
                hintRect.Size,
                NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }

    // Helper Text
    if (_showAssistiveText && isFocused && !_errorState)
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            NativeText.DrawTransparentText(
                HelperText,
                SkinManager.getTextBoxFontBySize(hintTextSize),
                Enabled ?
                    !_errorState || (!userTextPresent && !isFocused) ?
                        isFocused ?
                            UseAccent ?
                                SkinManager.ColorScheme.AccentColor :
                                SkinManager.ColorScheme.PrimaryColor :
                            SkinManager.TextMediumEmphasisColor :
                        SkinManager.BackgroundHoverRedColor :
                    SkinManager.TextDisabledOrHintColor,
                helperTextRect.Location,
                helperTextRect.Size,
                NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }

    // Error Message
    if (_showAssistiveText && _errorState && ErrorMessage != null)
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            NativeText.DrawTransparentText(
                ErrorMessage,
                SkinManager.getTextBoxFontBySize(hintTextSize),
                Enabled ?
                    SkinManager.BackgroundHoverRedColor :
                    SkinManager.TextDisabledOrHintColor,
                helperTextRect.Location,
                helperTextRect.Size,
                NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }
}













protected override void OnPaint(PaintEventArgs pevent)
{
    Graphics g = pevent.Graphics;

    // Arka planı kullanıcı tanımlı BackColor ile temizle
    g.Clear(this.BackColor);

    // ComboBox yüzeyini doldur
    using (SolidBrush backgroundBrush = new SolidBrush(this.BackColor))
    {
        g.FillRectangle(backgroundBrush, ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, LINE_Y);
    }

    // Seçili renk (accent veya primary)
    Color SelectedColor = UseAccent ? SkinManager.ColorScheme.AccentColor : SkinManager.ColorScheme.PrimaryColor;
    SolidBrush SelectedBrush = new SolidBrush(SelectedColor);

    // Ok simgesi çizimi
    System.Drawing.Drawing2D.GraphicsPath pth = new System.Drawing.Drawing2D.GraphicsPath();
    PointF TopRight = new PointF(this.Width - 0.5f - SkinManager.FORM_PADDING, (this.Height >> 1) - 2.5f);
    PointF MidBottom = new PointF(this.Width - 4.5f - SkinManager.FORM_PADDING, (this.Height >> 1) + 2.5f);
    PointF TopLeft = new PointF(this.Width - 8.5f - SkinManager.FORM_PADDING, (this.Height >> 1) - 2.5f);
    pth.AddLine(TopLeft, TopRight);
    pth.AddLine(TopRight, MidBottom);

    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
    g.FillPath(
        Enabled ?
            (DroppedDown || Focused ? SelectedBrush : SkinManager.TextHighEmphasisBrush)
            : new SolidBrush(DrawHelper.BlendColor(SkinManager.TextHighEmphasisColor, SkinManager.SwitchOffDisabledThumbColor, 197)),
        pth);
    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

    // Hint Text Ayarları
    bool userTextPresent = SelectedIndex >= 0;
    Rectangle hintRect = new Rectangle(SkinManager.FORM_PADDING, ClientRectangle.Y, Width, LINE_Y);
    int hintTextSize = 16;

    // Alt çizgi
    g.FillRectangle(SkinManager.DividersAlternativeBrush, 0, LINE_Y, Width, 1);

    if (!_animationManager.IsAnimating())
    {
        if (hasHint && UseTallSize && (DroppedDown || Focused || SelectedIndex >= 0))
        {
            hintRect = new Rectangle(SkinManager.FORM_PADDING, TEXT_SMALL_Y, Width, TEXT_SMALL_SIZE);
            hintTextSize = 12;
        }

        if (DroppedDown || Focused)
        {
            g.FillRectangle(SelectedBrush, 0, LINE_Y, Width, 2);
        }
    }
    else
    {
        double animationProgress = _animationManager.GetProgress();

        // Hint animasyonu
        if (hasHint && UseTallSize)
        {
            hintRect = new Rectangle(
                SkinManager.FORM_PADDING,
                userTextPresent && !_animationManager.IsAnimating() ? TEXT_SMALL_Y : ClientRectangle.Y + (int)((TEXT_SMALL_Y - ClientRectangle.Y) * animationProgress),
                Width,
                userTextPresent && !_animationManager.IsAnimating() ? TEXT_SMALL_SIZE : (int)(LINE_Y + (TEXT_SMALL_SIZE - LINE_Y) * animationProgress));
            hintTextSize = userTextPresent && !_animationManager.IsAnimating() ? 12 : (int)(16 + (12 - 16) * animationProgress);
        }

        int LineAnimationWidth = (int)(Width * animationProgress);
        int LineAnimationX = (Width / 2) - (LineAnimationWidth / 2);
        g.FillRectangle(SelectedBrush, LineAnimationX, LINE_Y, LineAnimationWidth, 2);
    }

    // Kullanıcı metni alanı
    Rectangle textRect = new Rectangle(
        SkinManager.FORM_PADDING,
        hasHint && UseTallSize ? (hintRect.Y + hintRect.Height) - 2 : ClientRectangle.Y,
        ClientRectangle.Width - SkinManager.FORM_PADDING * 3 - 8,
        hasHint && UseTallSize ? LINE_Y - (hintRect.Y + hintRect.Height) : LINE_Y);

    g.Clip = new Region(textRect);

    using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
    {
        NativeText.DrawTransparentText(
            Text,
            SkinManager.getLogFontByType(MaterialSkinManager.fontType.Subtitle1),
            Enabled ? SkinManager.TextHighEmphasisColor : SkinManager.TextDisabledOrHintColor,
            textRect.Location,
            textRect.Size,
            NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
    }

    g.ResetClip();

    // Hint Text çizimi
    if (hasHint && (UseTallSize || String.IsNullOrEmpty(Text)))
    {
        using (NativeTextRenderer NativeText = new NativeTextRenderer(g))
        {
            NativeText.DrawTransparentText(
                Hint,
                SkinManager.getTextBoxFontBySize(hintTextSize),
                Enabled ?
                    (DroppedDown || Focused ? SelectedColor : SkinManager.TextMediumEmphasisColor)
                    : SkinManager.TextDisabledOrHintColor,
                hintRect.Location,
                hintRect.Size,
                NativeTextRenderer.TextAlignFlags.Left | NativeTextRenderer.TextAlignFlags.Middle);
        }
    }
}
