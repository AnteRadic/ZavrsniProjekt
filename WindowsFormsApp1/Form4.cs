using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form4 : Form
    {
<<<<<<< HEAD
        private BindingSource animalsBinding = new BindingSource();

=======
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        public Form4()
        {
            InitializeComponent();

            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            button1.Click += Button1_Click;

            animalsBinding.DataSource = AnimalData.Animals;

            // show all animals initially
            LoadComboBox();
<<<<<<< HEAD
            LoadListBox(AnimalData.Animals);

            var bl = AnimalData.Animals as IBindingList;
            if (bl != null)
                bl.ListChanged += (s, e) =>
                {
                    LoadComboBox();
                    ApplyCurrentSelection();
                };
        }

        private bool IsUdomljen(Animal a)
        {
            if (a == null) return false;
            return !string.IsNullOrEmpty(a.Napomena) &&
                   a.Napomena.IndexOf("udomljen", StringComparison.OrdinalIgnoreCase) >= 0;
=======
            
            AnimalRepository.Animals.Add(new Animal { Name = "Novi", Vrsta = "Pas", Status = "Dostupan" });
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void LoadComboBox()
        {
<<<<<<< HEAD
            // populate species from all animals (so user can select any species)
            var vrste = AnimalData.Animals
                .Select(a => a.Vrsta)
                .Where(v => !string.IsNullOrEmpty(v))
=======
            var filters = AnimalRepository.Animals.Select(a => a.Vrsta).Distinct()
                .Concat(AnimalRepository.Animals.Select(a => a.Status).Distinct())
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
                .Distinct()
                .ToList();

            vrste.Insert(0, "Svi");
            comboBox1.DataSource = vrste;
        }

        private void LoadListBox(IEnumerable<Animal> list)
        {
            listBox1.Items.Clear();
            foreach (var animal in list)
                listBox1.Items.Add(animal);
        }

        private void ApplyCurrentSelection()
        {
            var sel = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(sel) || sel == "Svi")
                LoadListBox(AnimalData.Animals);
            else
                ComboBox1_SelectedIndexChanged(this, EventArgs.Empty);
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = comboBox1.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selected)) return;

            if (selected == "Svi")
<<<<<<< HEAD
                LoadListBox(AnimalData.Animals);
            else
                // show all animals of the selected species (no IsUdomljen filter)
                LoadListBox(AnimalData.Animals.Where(a => string.Equals(a.Vrsta, selected, StringComparison.OrdinalIgnoreCase)));
=======
            {
                LoadListBox(AnimalRepository.Animals);
            }
            else
            {
                var filtered = AnimalRepository.Animals.Where(a => a.Vrsta == selected || a.Status == selected);
                LoadListBox(filtered);
            }
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        public void RefreshAnimals()
        {
            LoadComboBox();
            LoadListBox(AnimalRepository.Animals);
        }

        public static void RefreshAllForm4Instances()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form4 form4)
                    form4.RefreshAnimals();
            }
        }
    }
}
