using System;
using System.Windows.Forms;

namespace Canteen_PosIventory_system.Devices
{
    /// <summary>
    /// Barcode input for the POS.
    ///
    /// Most USB barcode scanners act like a keyboard: they "type" the code and press Enter.
    /// This class listens for that, so a real scanner works as soon as it is plugged in,
    /// with no driver or code change. Until then you can type a code in the box and press Enter.
    ///
    /// How it works
    ///  - The scan box (a TextBox) turns "code + Enter" into the Scanned event.
    ///  - If focus is somewhere else on the form (a product tile, the cart), the first character
    ///    of a scan moves focus into the scan box, so no scan is lost.
    ///
    /// To plug in other hardware later (serial / COM scanner, camera), call Simulate(code)
    /// from that driver's "data received" event. Everything after that is the same.
    /// </summary>
    public class BarcodeScanner
    {
        private readonly Form _owner;
        private readonly TextBox _input;

        /// <summary>Raised on the UI thread with the scanned or typed code (never empty).</summary>
        public event Action<string> Scanned;

        public BarcodeScanner(Form owner, TextBox input)
        {
            _owner = owner;
            _input = input;

            _input.KeyDown += Input_KeyDown;
            _owner.KeyPreview = true;
            _owner.KeyPress += Owner_KeyPress;
        }

        /// <summary>Pretend a code was scanned. Used for testing and by future scanner drivers.</summary>
        public void Simulate(string code)
        {
            code = (code ?? "").Trim();
            if (code.Length == 0) return;

            Action<string> handler = Scanned;
            if (handler != null) handler(code);
        }

        /// <summary>Put the cursor in the scan box.</summary>
        public void Focus()
        {
            _input.Focus();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;   // no "ding" sound

            string code = _input.Text.Trim();
            _input.Clear();
            Simulate(code);
        }

        // A scan started while another control (not a text box) had focus: redirect it.
        private void Owner_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (_input.Focused || _owner.ActiveControl is TextBoxBase) return;
            if (char.IsControl(e.KeyChar)) return;

            // + - = are the cart shortcuts (quantity up / down), not the start of a barcode.
            if (e.KeyChar == '+' || e.KeyChar == '-' || e.KeyChar == '=') return;

            _input.Focus();
            _input.AppendText(e.KeyChar.ToString());
            e.Handled = true;
        }
    }
}
