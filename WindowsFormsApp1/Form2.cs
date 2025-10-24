using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        private System.Windows.Forms.ListBox listBoxAnimals;

        public Form2()
        {
            InitializeComponent();

            // wire events
            button1.Click += Button1_Click;
<<<<<<< HEAD
            pictureBox1.DoubleClick += PictureBox1_DoubleClick;

            // optional: configure openFileDialog default filter
            openFileDialog1.Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog1.Title = "Odaberite sliku";
        }

        private void PictureBox1_DoubleClick(object sender, EventArgs e)
=======
            pictureBox1.Click += PictureBox1_Click;

           
            listBoxAnimals.DataSource = AnimalRepository.Animals;
            listBoxAnimals.DisplayMember = "Name";
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string ime = textBox3.Text;
            string vrsta = textBox2.Text;
            string pasmina = textBox1.Text;
            string spol = radioButton1.Checked ? "M" : (radioButton2.Checked ? "Ž" : "");
            int dob = (int)numericUpDown1.Value;
            DateTime datumDolaska = dateTimePicker1.Value;
            bool cjepljen = checkBox1.Checked;
            bool kastriran = checkBox2.Checked;
            string napomena = textBox4.Text;

            
            var a = new Animal
            {
                Name = ime,
                Vrsta = vrsta,
                
                Status = string.IsNullOrWhiteSpace(napomena) ? "Dostupan" : napomena
            };

            AnimalRepository.Add(a);

           
            listBoxAnimals.SelectedItem = a;

            MessageBox.Show(
                $"Ime: {ime}\nVrsta: {vrsta}\nPasmina: {pasmina}\nSpol: {spol}\nDob: {dob}\nDatum dolaska: {datumDolaska.ToShortDateString()}\nCjepljen: {cjepljen}\nKastriran: {kastriran}\nNapomena: {napomena}",
                "Podaci o životinji",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void PictureBox1_Click(object sender, EventArgs e)
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // show selected image in pictureBox
                pictureBox1.ImageLocation = openFileDialog1.FileName;
            }
        }

<<<<<<< HEAD
        private void Button1_Click(object sender, EventArgs e)
        {
            // create new Animal and populate from form controls
            var animal = new Animal
            {
                Name = textBox3.Text.Trim(),
                Vrsta = textBox2.Text.Trim(),
                Pasmina = textBox1.Text.Trim(),
                Spol = radioButton1.Checked ? "M" : (radioButton2.Checked ? "Ž" : string.Empty),
                Dob = (int)numericUpDown1.Value,
                Cjepljen = checkBox1.Checked,
                Kastriran = checkBox2.Checked,
                Napomena = textBox4.Text.Trim(),
                ImagePath = pictureBox1.ImageLocation 
            };

            // add to shared, observable list so other forms update automatically
            AnimalData.Animals.Add(animal);

          
            string msg =
                $"Životinja dodana!\n" +
                $"Ime: {animal.Name}\n" +
                $"Vrsta: {animal.Vrsta}\n" +
                $"Pasmina: {animal.Pasmina}\n" +
                $"Spol: {animal.Spol}\n" +
                $"Dob: {animal.Dob}\n" +
                $"Cjepljen: {(animal.Cjepljen ? "Da" : "Ne")}\n" +
                $"Kastriran: {(animal.Kastriran ? "Da" : "Ne")}\n" +
                $"Napomena: {animal.Napomena}\n" +
                $"Slika: {(string.IsNullOrEmpty(animal.ImagePath) ? "Nije odabrana" : animal.ImagePath)}";

            MessageBox.Show(
                msg,
                "Unos uspješan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            ClearForm();
        }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            numericUpDown1.Value = numericUpDown1.Minimum;
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            pictureBox1.Image = null;
            pictureBox1.ImageLocation = null;
=======
        private void Form2_Load(object sender, EventArgs e)
        {
            
            AnimalRepository.AnimalAdded += OnAnimalAdded;
        }

        private void OnAnimalAdded(Animal a)
        {
          
            listBoxAnimals.SelectedItem = a;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            AnimalRepository.AnimalAdded -= OnAnimalAdded;
            base.OnFormClosed(e);
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }
    }
}
