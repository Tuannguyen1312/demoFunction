using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Demofunction
{
    public partial class form1 : Form
    {

        SqlConnection conn;
        public form1()
        {
            InitializeComponent();
            conn = new SqlConnection("server = WINDOWS-11; database = ProductManagement1 ; integrated security = true ");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void form1_Load(object sender, EventArgs e)
        {
            conn.Open();
            MessageBox.Show(this ,"successful", "results",MessageBoxButtons.OK);
            conn.Close();
            FillData();
            GetCategory();
            GetSuppliers();
        }

        public void FillData()
        {
            conn.Open();
            string query = "select * from tblProducts ";
            DataTable dt = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            adapter.Fill(dt);   
            grvProduct.DataSource = dt;
            conn.Close();
        }
        // lay toan bo du ieu ra datagridview

        public void GetCategory()
        {
            conn.Open();
            string query = "select category_id , category_name from tblCategories";
            DataTable dataTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
            dataAdapter.Fill(dataTable);
            cbCategory.DataSource = dataTable;
            cbCategory.DisplayMember = "category_name";
            cbCategory.ValueMember = "category_id";
            conn.Close();
        }
        public void GetSuppliers()
        {
            conn.Open();
            string query = "select supplier_id, supplier_name from tblSuppliers";
            DataTable dataTable = new DataTable();
            SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
            dataAdapter.Fill(dataTable);
            cbSupplier.DataSource = dataTable;
            cbSupplier.DisplayMember = "supplier_name";
            cbSupplier.ValueMember = "supplier_id";
            conn.Close();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            conn.Open();
            string insert = "insert into tblProducts values (@id, @name, @quantity, @catid, @supid)";
            SqlCommand cmd = new SqlCommand(insert, conn);
            cmd.Parameters.Add("@id", SqlDbType.Int);
            cmd.Parameters["@id"].Value = txtProductID.Text;

            cmd.Parameters.Add("@name", SqlDbType.VarChar);
            cmd.Parameters["@name"].Value = txtProductName.Text;

            cmd.Parameters.Add("@quantity", SqlDbType.Int);
            cmd.Parameters["@quantity"].Value = txtProductQuantity.Text;

            cmd.Parameters.Add("@catid", SqlDbType.Int);
            cmd.Parameters["@catid"].Value = cbCategory.SelectedValue.ToString();

            cmd.Parameters.Add("@supid", SqlDbType.Int);
            cmd.Parameters["@supid"].Value = cbSupplier.SelectedValue.ToString();

            cmd.ExecuteNonQuery();

            conn.Close();
            FillData();

        }

        private void grvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) { 
            
                DataGridViewRow row = this.grvProduct.Rows[e.RowIndex];
                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtProductQuantity.Text = row.Cells["Quantity"].Value.ToString();
                cbCategory.SelectedValue = row.Cells["CategoryID"].Value.ToString();
                cbSupplier.SelectedValue = row.Cells["SupplierID"].Value.ToString();
            }
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do you want to edit?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string update = "update tblProducts set product_name = @name, quantity = @quantity, category_id = @catid, supplier_id = @supid where product_id = @id";
                conn.Open();
                SqlCommand cmd = new SqlCommand(update, conn);
                cmd.Parameters.Add("@id", SqlDbType.Int);
                cmd.Parameters["@id"].Value = txtProductID.Text;

                cmd.Parameters.Add("@name", SqlDbType.VarChar);
                cmd.Parameters["@name"].Value = txtProductName.Text;

                cmd.Parameters.Add("@quantity", SqlDbType.Int);
                cmd.Parameters["@quantity"].Value = txtProductQuantity.Text;

                cmd.Parameters.Add("@catid", SqlDbType.Int);
                cmd.Parameters["@catid"].Value = cbCategory.SelectedValue.ToString();

                cmd.Parameters.Add("@supid", SqlDbType.Int);
                cmd.Parameters["@supid"].Value = cbSupplier.SelectedValue.ToString();

                int i = cmd.ExecuteNonQuery();
                if (i > 0)
                {
                    conn.Close();
                    FillData();
                    ClearData();
                    MessageBox.Show(this, "Updated successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Do you want to detete?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                conn.Open();
                string delete = "delete from tblProducts where product_id = @id";
                SqlCommand cmd = new SqlCommand(delete, conn);

                cmd.Parameters.Add("@id", SqlDbType.Int);
                cmd.Parameters["@id"].Value = txtProductID.Text;

                cmd.ExecuteNonQuery();
                conn.Close();
                FillData();
                ClearData();
                MessageBox.Show(this, "Deteted successfully!", "Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ClearData()
        {
            txtProductID.Text = " ";
            txtProductName.Clear();
            txtProductQuantity.Clear();
        }


    }
}
