using OpenTap;
using System;
using System.Linq;

namespace OpenTap.Plugins.XSA
{
    public partial class XSA: ScpiInstrument
    {

        #region SCREEN / DISPLAY COMMANDS
        // 1) list screens  --> returns string[]
        public string[] ListScreens()
        {
            string raw;

            // try CAT first
            try
            {
                raw = ScpiQuery(":INST:SCR:CAT?").Trim();
            }
            catch
            {
                // fall back to LIST?
                try { raw = ScpiQuery(":INST:SCR:LIST?").Trim(); }
                catch { raw = string.Empty; }
            }

            if (string.IsNullOrEmpty(raw))
                return Array.Empty<string>();

            var names = raw
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim().Trim('"'))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();

            return names;
        }

        // 2) get active screen  --> string
        public string GetActiveScreen()
        {
            try
            {
                var active = ScpiQuery<string>(":INST:SCR:SEL?").Trim().Trim('"');
                return active;
            }
            catch
            {
                return string.Empty;
            }
        }



        // 4) activate by name
        public void ActivateScreen(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Screen name cannot be empty.", nameof(name));

            try
            {
                ScpiCommand($":INST:SCR:SEL \"{name}\"");
            }
            catch
            {
                // some firmwares use :ACT
                ScpiCommand($":INST:SCR:ACT \"{name}\"");
            }

            ScpiQuery("*OPC?");
        }

        // 5) delete active
        public void DeleteActiveScreen()
        {
            ScpiCommand(":INST:SCR:DEL");
            ScpiQuery("*OPC?");
        }

        // 6) rename active
        public void RenameActiveScreen(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("New name cannot be empty.", nameof(newName));

            ScpiCommand($":INST:SCR:REN \"{newName}\"");
            ScpiQuery("*OPC?");
        }

        // 7) delete all
        public void DeleteAllScreens()
        {
            ScpiCommand(":INST:SCR:DEL:ALL");
            ScpiQuery("*OPC?");
        }

        #endregion

        #region  VIEW COMMANDS
        public void SetBasicView(BasicView view)
        {
            string token;

            switch (view)
            {
                case BasicView.Normal:
                    token = "NORM";
                    break;

                case BasicView.Spectrogram:
                    token = "SPEC";
                    break;

                case BasicView.TraceZoom:
                    token = "TZOOM";
                    break;

                case BasicView.ZoneSpan:
                    token = "ZSP";
                    break;

                default:
                    token = "NORM";
                    break;
            }

            ScpiCommand(":DISP:VIEW:SEL {0}", token);
            ScpiQuery("*OPC?");
        }

        /// <summary>
        /// Selects an advanced (user-defined) view by name.
        /// </summary>
        public void SetAdvancedView(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            ScpiCommand(":DISP:VIEW:ADV:SEL \"{0}\"", name);
            ScpiQuery("*OPC?");
        }

        #endregion
        public void DoScreenAction(XSA.ScreenAction action, string screenName = "", string newName = "")
        {
            switch (action)
            {
                case ScreenAction.ListAllScreens:
                    var all = ListScreens();
                    var active = GetActiveScreen();
                    Log.Info(all.Length == 0 ? "No screens." : $"Total screens: {all.Length}");
                    for (int i = 0; i < all.Length; i++)
                    {
                        string prefix = all[i].Equals(active, StringComparison.OrdinalIgnoreCase) ? "▶ " : "  ";
                        Log.Info("{0}{1}. {2}", prefix, i + 1, all[i]);
                    }
                    break;

                case ScreenAction.ShowActiveScreen:
                    var act = GetActiveScreen();
                    Log.Info("Active screen: \"{0}\"", string.IsNullOrEmpty(act) ? "(none)" : act);
                    break;



                case ScreenAction.ActivateByName:
                    ActivateScreen(screenName);
                    break;

                case ScreenAction.DeleteActive:
                    DeleteActiveScreen();
                    break;

                case ScreenAction.RenameActive:
                    RenameActiveScreen(newName);
                    break;

                case ScreenAction.DeleteAllScreen:
                    DeleteAllScreens();
                    break;
            }
        }
    }
}
