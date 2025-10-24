using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form5 : Form
    {
<<<<<<< HEAD
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private BindingSource animalsBinding = new BindingSource();
=======
        private class Animal
        {
            public string Name { get; set; }
            public string Vrsta { get; set; }
            public string Status { get; set; }
            public override string ToString() => Name;
        }

        private static class AnimalRepository
        {
            public static List<Animal> Animals { get; } = new List<Animal>
            {
                new Animal { Name = "Mau", Vrsta = "Pas", Status = "Dostupan" },
                new Animal { Name = "Maza", Vrsta = "Mačka", Status = "Dostupan" }
            };
        }
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2

        public Form5()
        {
            InitializeComponent();

            // Initialize the radio buttons
            radioButton1 = new RadioButton { Text = "M", Location = new System.Drawing.Point(10, 10) };
            radioButton2 = new RadioButton { Text = "Ž", Location = new System.Drawing.Point(10, 40) };

            // Add the radio buttons to the form
            Controls.Add(radioButton1);
            Controls.Add(radioButton2);

            // bind listBox to shared observable collection so UI updates automatically
            animalsBinding.DataSource = AnimalData.Animals;
            listBox1.DataSource = animalsBinding;
            // show the name in the list; ToString would also work if preferred
            listBox1.DisplayMember = nameof(Animal.Name);
            // no pre-selection
            listBox1.SelectedIndex = -1;

            listBox1.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
<<<<<<< HEAD

            // kept for compatibility; it will no longer manually populate the list
            LoadAnimals();
        }

        private void LoadAnimals()
        {
            // the listbox is data-bound; keep method to avoid breaking other code
            // ensure binding source is up-to-date
            animalsBinding.ResetBindings(false);
        }

        private void LoadListBox(IEnumerable<Animal> list)
        {
            // keep legacy method if other forms call it
            listBox1.DataSource = null;
            listBox1.Items.Clear();
            foreach (var animal in list)
                listBox1.Items.Add(animal);
=======
            button1.Click += Button1_Click;

           
            listBox1.DataSource = AnimalRepository.Animals;
            listBox1.DisplayMember = "Name";
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Animal selectedAnimal)
            {
<<<<<<< HEAD
                // map fields to the designer textboxes
                textBox1.Text = selectedAnimal.Name ?? "";
                textBox3.Text = selectedAnimal.Vrsta ?? "";
                textBox4.Text = selectedAnimal.Pasmina ?? "";
                textBox2.Text = selectedAnimal.Dob.ToString();

                // Clear adoption/contact fields unless you store them in Animal
                textBox7.Text = "";
                textBox6.Text = "";
                textBox5.Text = "";
=======
                textBox1.Text = selectedAnimal.Name;
                textBox3.Text = selectedAnimal.Vrsta;
                
                textBox2.Text = "";
                textBox4.Text = "";
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
            }
            else
            {
                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
                textBox7.Text = "";
            }
        }

        // Kod filtriranja:
        private void FilterAnimals(string selected)
        {
<<<<<<< HEAD
            var filtered = AnimalData.Animals.Where(a => a.Vrsta == selected);
            LoadListBox(filtered);
=======
            
            if (listBox1.SelectedItem is Animal selectedAnimal)
            {
                string imeUdomitelja = textBox7.Text;
                string prezimeUdomitelja = textBox6.Text;
                string kontakt = textBox5.Text;
                DateTime datumUdomljavanja = dateTimePicker1.Value;

                selectedAnimal.Status = "Udomljen";

              
                Form4.RefreshAllForm4Instances();

                MessageBox.Show(
                    $"Životinja: {selectedAnimal.Name} ({selectedAnimal.Vrsta})\n" +
                    $"Udomitelj: {imeUdomitelja} {prezimeUdomitelja}\n" +
                    $"Kontakt: {kontakt}\n" +
                    $"Datum udomljavanja: {datumUdomljavanja.ToShortDateString()}",
                    "Potvrda udomljavanja",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            else
            {
                MessageBox.Show("Nije odabrana životinja.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void Form5_Load(object sender, EventArgs e)
        {

            }
    }
}
