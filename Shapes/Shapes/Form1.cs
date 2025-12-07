using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//Shapes, By Isaiah Wolf
namespace Shapes
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        Cube cub = new Cube();
        Sphere sph = new Sphere();
        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayCube();
            DisplaySphere();
        }
        void DisplayCube()
        {
            cubeSizeLabel.Text = cub.Size.ToString("n");
            cubeVolLabel.Text = cub.Volume.ToString("n");
            cubeAreaLabel.Text = cub.SurfaceArea.ToString("n");
        }
        void DisplaySphere()
        {
            sphereSizeLabel.Text = sph.Size.ToString("n");
            sphereVolLabel.Text = sph.Volume.ToString("n");
            sphereAreaLabel.Text = sph.SurfaceArea.ToString("n");
        }

        private void createbutton_Click(object sender, EventArgs e)
        {

        }

        private void enlargeButton_Click(object sender, EventArgs e)
        {
            cub.Enlarge();
            sph.Enlarge();
            DisplayCube();
            DisplaySphere();
        }
    }
}
