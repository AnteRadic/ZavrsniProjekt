using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
<<<<<<< HEAD
        // Example data structure for animals
        // (use shared Animal from AnimalData instead of a local type)
=======
        
        private class Animal
        {
            public string Ime { get; set; }
            public Image Slika { get; set; }
            public override string ToString() => Ime;
        }
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2

        private BindingSource animalsBinding = new BindingSource();

        public Form3()
        {
            InitializeComponent();

<<<<<<< HEAD
            // Bind to the shared, observable list so new entries appear automatically
            animalsBinding.DataSource = AnimalData.Animals;
            listBox1.DataSource = animalsBinding;
            listBox1.DisplayMember = nameof(Animal.Name);

            var bl = AnimalData.Animals as IBindingList;
            if (bl != null)
                bl.ListChanged += (s, e) => animalsBinding.ResetBindings(false);

            listBox1.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
=======
            
            listBoxAnimals.DataSource = AnimalRepository.Animals;
            listBoxAnimals.DisplayMember = "Name";
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxAnimals.SelectedItem is Animal selectedAnimal)
            {
                // Show image from stored path if available and exists
                if (!string.IsNullOrEmpty(selectedAnimal.ImagePath) && File.Exists(selectedAnimal.ImagePath))
                {
                    pictureBox1.ImageLocation = selectedAnimal.ImagePath;
                }
                else
                {
                    // fallback to embedded resources for known names or clear
                    pictureBox1.ImageLocation = null;
                    pictureBox1.Image = null;
                    switch (selectedAnimal.Name)
                    {
                        case "Maza":
                            pictureBox1.Image = Properties.Resources.maza;
                            break;
                        case "Mau":
                            pictureBox1.Image = Properties.Resources.mau;
                            break;
                    }
                }
            }
            else
            {
                pictureBox1.ImageLocation = null;
                pictureBox1.Image = null;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}
