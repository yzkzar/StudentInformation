using System;
using System.Windows.Forms;

namespace StudentInformation.UI.Dashboard
{
    public partial class DashboardForm : Form
    {
        public static DashboardForm Instance { get; private set; }

        public DashboardForm()
        {
            InitializeComponent();
            Instance = this;
        }
    }
}
