using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Item_Management_System_McguireManangan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ProcessAdd()
        {
            try
            {
                string code = txtItemCode.Text.Trim();
                string code = txtItemName.Text.Trim();

                if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Please enter both the Code and the Name.");
                    return;
                }
                if (!inventory.ContainsKey(code))
                {
                    inventory.Add(code, name);
                    lstDisplay.Items.Add(code + " - " + name);

                    txtItemCode.Clear();
                    txtItemName.Clear();
                    txtItemCode.Focus();
                }
                else
                {
                    MessageBox.Show("This Item Code already exists.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void ProcessDelete()
        {
            if (lstDisplay.SelectItem != null)
            {
                string selected = lstDisplay.SelectedItem.ToString();
                string code = selected.Split('-')[0].Trim();

                inventory.Remove(code);
                lstDisplay.Items.RemoveAt(lstDisplay.SelectedIndex);
            }
        }
    

        private void btnAddClick_Click(object sender, EventArgs e)
        {
        ProcessAdd();
        }

        private void tsbtnAddClick_Click(object sender, EventArgs e)
        {
        ProcessAdd();
        }

        private void tsbtnDeleteClick_Click(object sender, EventArgs e)
        {
        ProcessDelete();
        }

        private void txtItemName_TextChanged(object sender, EventArgs e)
        {
       
        }

        private void Form1_Load(object sender, EventArgs e)
        {
       
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuClearAll_Click(object sender, EventArgs e)
        {
            inventory.Clear();
            lstDisplay.Items.Clear();
        }
    }
}
