using OpenTap;

namespace OpenTap.Plugins.XSA
{
    public partial class XSA : ScpiInstrument
    {
        // Ensure we are in SA app (safe no-op if already there)
        private void EnsureSaApp()
        {
            ScpiCommand(":INST:CONF:SA:SANalyzer");
            ScpiQuery("*OPC?");
        }

        public void SetInputImpedance(InputImpedance z)
        {
            EnsureSaApp();
            var value = ((int)z).ToString(); // "50" or "75"
            ScpiCommand(":SENSe:CORRection:IMPedance:INPut:MAGNitude {0}", value);
            ScpiQuery("*OPC?");
        }

        public void SetPreamp(bool enable, PreampBand band)
        {
            EnsureSaApp();
            ScpiCommand(":SENSe:POWer:RF:GAIN:STATe {0}", enable ? 1 : 0);
            var token = (band == PreampBand.LOW) ? "LOW" : "FULL";
            ScpiCommand(":SENSe:POWer:RF:GAIN:BAND {0}", token);
            ScpiQuery("*OPC?");
        }

        public void SetInputSource(InputSource source)
        {
            EnsureSaApp();
            var token = (source == InputSource.RF) ? "RF" : "EMIXer"; // instrument expects EMIXer
            ScpiCommand(":SENSe:FEED {0}", token);
            ScpiQuery("*OPC?");
        }
    }
}
