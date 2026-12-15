using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using System.Diagnostics;

namespace ScanPrintApp.Views
{
    public partial class ScanView : UserControl
    {
        private int m_number;
        private bool m_isWriting = false;

        public ScanView()
        {
            InitializeComponent();
            ScanInput.AttachedToVisualTree += HandleAttach;
            ScanInput.DetachedFromVisualTree += HandleDetach;
        }

        private void HandleAttach(object? sender, VisualTreeAttachmentEventArgs e)
        {
            ScanInput.Focus();
        }

        private void HandleDetach(object? sender, VisualTreeAttachmentEventArgs e)
        {
            ScanInput.AttachedToVisualTree -= HandleAttach;
            ScanInput.DetachedFromVisualTree -= HandleDetach;
        }

        // an elegant solution (this little code took me 2 hours haha)
        // adds ALL possible UTF16 characters!
        private void OnKeyboardKeyDown(object? sender, KeyEventArgs e)
        {
            if (!m_isWriting && e.PhysicalKey == PhysicalKey.AltLeft)
            {
                m_isWriting = true;
                m_number = 0;
                return;
            }

            int digit = GetNumpadDigit(e.PhysicalKey);

            if (digit < 0)
            {
                m_isWriting = false;
                m_number = 0;
                return;
            }
           
            m_number = (m_number * 10) + digit;
        }

        private void OnKeyboardKeyUp(object? sender, KeyEventArgs e)
        {
            if (e.PhysicalKey != PhysicalKey.AltLeft)
                return;

            m_isWriting = false;

            if (m_number == 0)
                return;

            // 2 allocations...
            string special = char.ConvertFromUtf32(m_number);
            ScanInput.Text = ScanInput.Text.Insert(ScanInput.CaretIndex, special);
            ScanInput.CaretIndex++;
        }

        private int GetNumpadDigit(PhysicalKey key)
        {
            switch (key)
            {
                case PhysicalKey.NumPad0:
                    return 0;
                case PhysicalKey.NumPad1:
                    return 1;
                case PhysicalKey.NumPad2:
                    return 2;
                case PhysicalKey.NumPad3:
                    return 3;
                case PhysicalKey.NumPad4:
                    return 4;
                case PhysicalKey.NumPad5:
                    return 5;
                case PhysicalKey.NumPad6:
                    return 6;
                case PhysicalKey.NumPad7:
                    return 7;
                case PhysicalKey.NumPad8:
                    return 8;
                case PhysicalKey.NumPad9:
                    return 9;
            }

            return -1;
        }
    }
}