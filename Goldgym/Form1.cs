using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Goldgym
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void masterdetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMemberDetails fmd = new frmMemberDetails();
            fmd.ShowDialog();
            fmd.MdiParent = this;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            goldgyminsert ggi = new goldgyminsert();
            ggi.ShowDialog();
            ggi.MdiParent=this;
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmRptmember frm = new FrmRptmember();
            frm.ShowDialog();
            frm.MdiParent=this;
        }
    }
}
