using System;
using System.Windows.Forms;
using Meeting.Client;

namespace Meeting.Server
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();

            // إضافة معلومات الفريق والمشرف
            labelTitle.Text = "مشروع خادم وعميل";
            labelSupervisor.Text = "إشراف المهندس محمد الإدريسي";
            labelPreparedBy.Text = "إعداد";
            labelNames.Text = "م. أيمن قمحان\nم. حازم العمري\nم. ضياء الحضرمي\nم. طارق العمري\nم. علي القواس";
        }

        private void btnServer_Click(object sender, EventArgs e)
        {
            ServerForm serverForm = new ServerForm();
            serverForm.Show();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            ClientForm clientForm = new ClientForm();
            clientForm.Show();
        }
    }
}