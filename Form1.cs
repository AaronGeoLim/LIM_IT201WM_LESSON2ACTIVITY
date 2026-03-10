using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace LIM_IT201WM_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboPrograms.Items.Add("BS Architecture");
            cboPrograms.Items.Add("BS Aeronautical Engineering");
            cboPrograms.Items.Add("BS Civil Engineering");
            cboPrograms.Items.Add("BS Computer Engineering");
            cboPrograms.Items.Add("BS Electrical Engineering");
            cboPrograms.Items.Add("BS Electronics Engineering");
            cboPrograms.Items.Add("BS Industrial Engineering");
            cboPrograms.Items.Add("BS Mechanical Engineering");

        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox23_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var openFile = new OpenFileDialog())
            {
                openFile.Filter = "Images|*.jpg;*.png;*.jpeg";

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        picStudent.Image = Image.FromFile(openFile.FileName);
                        picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not load image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var dataRow = new string[]
            {
                txtCourseCode.Text,
                txtCourseDesc.Text,
                txtUnitLec.Text,
                txtUnitLab.Text,
                txtCreditUnits.Text,
                txtTime.Text,
                txtDay.Text
            };
            try
            {
                dgvRecords.Rows.Add((object[])dataRow);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add row: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNewCancel_Click(object sender, EventArgs e)
        {
            txtStudentName.Clear();
            txtStudentNum.Clear();
            txtCourseCode.Clear();
            txtCourseDesc.Clear();
            txtUnitLec.Clear();
            txtUnitLab.Clear();
            txtCreditUnits.Clear();
            txtYearLevel.Clear();
            txtTime.Clear();
            txtDay.Clear();

            cboPrograms.SelectedIndex = -1;
            picStudent.Image = null;

            dgvRecords.Rows.Clear();
        }

        private void txtYearLevel_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void txtCourseCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
