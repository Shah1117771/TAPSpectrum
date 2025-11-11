using OpenTap;
using System;
using static OpenTap.Plugins.XSA.XSA;

namespace OpenTap.Plugins.XSA
{
    public partial class XSA : ScpiInstrument
    {


        #region PRESET / POWER / SYSTEM COMMANDS

        public void DoPreset(XSA.PresetAction action)
        {
            switch (action)
            {
                case PresetAction.ModePreset:
                    ScpiCommand(":SYST:PRES");
                    break;

                case PresetAction.AppDefault:
                    ScpiCommand(":INST:DEF");
                    break;

                case PresetAction.ScreenDefault:
                    ScpiCommand(":SYST:DEF SCR");
                    break;

                case PresetAction.FullModePreset:
                    ScpiCommand(":SYST:PRES:FULL");
                    break;

                case PresetAction.RestoreDefaultAllMode:
                    ScpiCommand(":SYST:DEF MOD");
                    break;

                case PresetAction.MeasurementPreset:
                    ScpiCommand(":CONF:SAN");
                    break;

                case PresetAction.PowerUp:
                    ScpiCommand(":SYST:PUP");
                    break;

                case PresetAction.RestartApp:
                    ScpiCommand(":SYST:PUP:PROC");
                    break;

                case PresetAction.ShutdownNormal:
                    ScpiCommand(":SYST:PDOW NORM");
                    break;

                case PresetAction.ShutdownForce:
                    ScpiCommand(":SYST:PDOW FORC");
                    break;

                case PresetAction.Logoff:
                    ScpiCommand(":SYST:LOFF");
                    break;
            }

            // Wait for command completion
            ScpiQuery("*OPC?");
            LogFirstError();
        }
        #endregion

        private void LogFirstError()
        {
            try
            {
                var err = ScpiQuery(":SYST:ERR?").Trim();
                Log.Info($":SYST:ERR? -> {err}");
            }
            catch
            {
                try
                {
                    var err2 = ScpiQuery(":SYST:ERR:ALL?").Trim();
                    Log.Info($":SYST:ERR:ALL? -> {err2}");
                }
                catch { }
            }
        }
    }
}
