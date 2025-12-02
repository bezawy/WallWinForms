using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Wall.Winforms.ViewModel;
using static Wall.Winforms.Data.IWallDataProvider;

namespace Winforms.Walls
{
    public partial class MainForm : Form
    {
        private readonly MainWallViewModel _viewModel;
        private readonly BindingSource _bindingSource = new BindingSource();
        public MainForm(UIDocument uidoc)
        {
            InitializeComponent();

            var dataProvider = new WallDataProvider(uidoc);
            _viewModel = new MainWallViewModel(dataProvider);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _viewModel.Load(); 
            }
           
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading walls: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //  bind — after data is loaded!
            _bindingSource.DataSource = _viewModel.Walls;
            dgridWalls.DataSource = _bindingSource;
            dgridWalls.AutoGenerateColumns = true;
            dgridWalls.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void btnWallsPoints_Click(object sender, EventArgs e)
        {
            try
            {
                _viewModel.ExtractPoints(); // ← Calls the new method
                MessageBox.Show("Points created successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
           
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnWallFaces_Click(object sender, EventArgs e)
        {
            try
            {
                _viewModel.WallByFaces();  // ← Calls the new method
                MessageBox.Show("Wall faces exported successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
