using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace CarRentalApp.UI
{
    public enum AppButtonKind
    {
        Primary,
        Secondary,
        Danger,
        OnDark
    }

    /// <summary>Düz, tek tip görünümlü düğme. Görünüm <see cref="Kind"/> ile seçilir.</summary>
    public class AppButton : Button
    {
        private AppButtonKind _kind = AppButtonKind.Primary;

        public AppButton()
        {
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Font = Theme.BodyStrong;
            ApplyKind();
        }

        [DefaultValue(AppButtonKind.Primary)]
        public AppButtonKind Kind
        {
            get { return _kind; }
            set
            {
                _kind = value;
                ApplyKind();
            }
        }

        // Enter tuşuna bağlı düğmede Windows'un çizdiği kalın siyah çerçeveyi engeller.
        public override void NotifyDefault(bool value)
        {
            base.NotifyDefault(false);
        }

        private void ApplyKind()
        {
            switch (_kind)
            {
                case AppButtonKind.Secondary:
                    SetColors(Theme.Surface, Theme.Ink, Theme.Canvas, Theme.Line);
                    break;
                case AppButtonKind.Danger:
                    SetColors(Theme.Surface, Theme.Danger, Theme.DangerTint, Theme.Danger);
                    break;
                case AppButtonKind.OnDark:
                    SetColors(Theme.Ink, Color.White, Theme.InkHover, Theme.Muted);
                    break;
                default:
                    SetColors(Theme.Bronze, Color.White, Theme.BronzeHover, Theme.Bronze);
                    break;
            }
        }

        private void SetColors(Color back, Color fore, Color hover, Color border)
        {
            BackColor = back;
            ForeColor = fore;
            FlatAppearance.BorderSize = 1;
            FlatAppearance.BorderColor = border;
            FlatAppearance.MouseOverBackColor = hover;
            FlatAppearance.MouseDownBackColor = hover;
        }
    }
}
