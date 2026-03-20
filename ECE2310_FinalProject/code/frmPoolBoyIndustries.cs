using System;
using System.Windows.Forms;

namespace PoolBoyIndustries
{
    public partial class frmPoolBoyIndustries : Form
    {
        /*////////////////////////////////////////////////////////////////////
         * D A T A   M E M B E R S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        const int NUMBER_OF_POOLS = 7;

        Location[] poolLocations = new Location[7]
        {
            new Location(4,  8),
            new Location(1,  3),
            new Location(4,  2),
            new Location(13, 1),
            new Location(12, 9),
            new Location(10, 5),
            new Location(6,  6)
        };

        Pool[] communityPools;
        MaintenanceCrew maintenanceCrew;

        /*////////////////////////////////////////////////////////////////////
         * C O N S T R U C T O R
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */
        public frmPoolBoyIndustries()
        {
            InitializeComponent();
            communityPools  = new Pool[NUMBER_OF_POOLS];
            maintenanceCrew = new MaintenanceCrew();
            ActiveControl   = btnBuildPools;
        }

        /*////////////////////////////////////////////////////////////////////
         * E V E N T   T R I G G E R E D   M E T H O D S
         *\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\\
         */

        private void btnBuildPools_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"0 Pools Have Been Built");

            for (int pool = 0; pool < communityPools.Length; pool++)
            {
                communityPools[pool] = new Pool(
                    poolLocations[pool].X_Coordinate,
                    poolLocations[pool].Y_Coordinate,
                    Utility.GetRandomTemp(),
                    "F");

                richTxtBxServiceList.Text += communityPools[pool].ToString() + "\n";

                MessageBox.Show($"{communityPools[pool].PoolCount} " +
                                $"Pools Have Been Built");
            }

            btnBuildPools.Enabled    = false;
            btnServicePools.Enabled  = true;
            btnServicePools.Focus();
        }

        private void btnServicePools_Click(object sender, EventArgs e)
        {
            richTxtBxServiceList.Clear();
            richTxtBxServiceList.Text =
                $"(Maintentance Crew at Maintenance Room " +
                $"{maintenanceCrew.NextPoolLocation.X_Coordinate}, " +
                $"{maintenanceCrew.NextPoolLocation.Y_Coordinate})\n" +
                $"\n" +
                $">>>>>>>>>>>>>>>>>>>>>\n" +
                $"\n";

            foreach (Pool pool in communityPools)
            {
                maintenanceCrew.MoveToNextPool(communityPools);

                foreach (Pool nextPool in communityPools)
                    if (nextPool.Location == maintenanceCrew.NextPoolLocation)
                        richTxtBxServiceList.Text += nextPool.ToString() +
                                                     "\nTEMP CHANGED TO\n\n";

                maintenanceCrew.SetNewTemperature(ref communityPools);

                foreach (Pool nextPool in communityPools)
                    if (nextPool.Location == maintenanceCrew.NextPoolLocation)
                        richTxtBxServiceList.Text += nextPool.ToString() + "\n" +
                                                     ">>>>>>>>>>>>>>>>>>>\n" +
                                                     "\n";

                maintenanceCrew.UpdateServicedPoolsList(communityPools);
            }

            richTxtBxServiceList.Text += "All Temperatures Changed";

            btnServicePools.Enabled      = false;
            btnResetServiceList.Enabled  = true;
            btnResetServiceList.Focus();
        }

        private void btnResetServiceList_Click(object sender, EventArgs e)
        {
            maintenanceCrew.ClearServicePoolsList();
            maintenanceCrew.ReturnToMaintenanceRoom();
            richTxtBxServiceList.Clear();

            btnResetServiceList.Enabled  = false;
            btnServicePools.Enabled      = true;
            btnServicePools.Focus();
        }

    } // end class Form
}
