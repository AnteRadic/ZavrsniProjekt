using System;
<<<<<<< HEAD
using System.Collections.Generic;
using System.ComponentModel;
=======
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form6 : Form
    {
<<<<<<< HEAD
        // Assuming 'inputName' is a control (e.g., TextBox) that was not initialized.
        private TextBox inputName;

=======
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        public Form6()
        {
            InitializeComponent();
            this.Load += Form6_Load;
<<<<<<< HEAD

            // Initialize the 'inputName' field to avoid the CS0649 warning.
            inputName = new TextBox();
            this.Controls.Add(inputName);

            var bl = AnimalData.Animals as IBindingList;
            if (bl != null)
                bl.ListChanged += (s, e) => UpdateStats();
        }

        private bool IsUdomljen(Animal a)
        {
            if (a == null) return false;
            return !string.IsNullOrEmpty(a.Napomena) &&
                   a.Napomena.IndexOf("udomljen", StringComparison.OrdinalIgnoreCase) >= 0;
=======
            
            AnimalRepository.AnimalAdded += OnAnimalAdded;
        }

        private void OnAnimalAdded(Animal a)
        {
            
            if (InvokeRequired) Invoke((Action)RefreshStats);
            else RefreshStats();
>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
        }

        private void Form6_Load(object sender, EventArgs e)
        {
<<<<<<< HEAD
            UpdateStats();
        }

        private void UpdateStats()
        {
            var list = AnimalData.Animals.Where(a => a != null).ToList();

            int ukupno = list.Count;
            int udomljeni = list.Count(IsUdomljen);
            int prisutni = ukupno - udomljeni;
            double prosjecnaDob = list.Any() ? list.Average(a => a.Dob) : 0.0;

            var poVrstama = list
                .GroupBy(a => string.IsNullOrEmpty(a.Vrsta) ? "(nepoznato)" : a.Vrsta)
                .Select(g => $"{g.Key}: {g.Count()}")
                .ToArray();

            var poPasmine = list
                .GroupBy(a => string.IsNullOrEmpty(a.Pasmina) ? "(nepoznato)" : a.Pasmina)
                .Select(g => $"{g.Key}: {g.Count()}")
                .ToArray();

=======
            RefreshStats();
        }

        private void RefreshStats()
        {
            var animals = AnimalRepository.Animals;
            int ukupno = animals.Count;
            int udomljeni = animals.Count(a => string.Equals(a.Status, "Udomljen", StringComparison.OrdinalIgnoreCase));
            int prisutni = ukupno - udomljeni;

          
            string prosjecnaDob = "N/A";

            var poVrstama = animals
                .GroupBy(a => a.Vrsta)
                .Select(g => $"{g.Key}: {g.Count()}")
                .ToArray();

>>>>>>> a4194ace3bb3f1a029ba67fb93e4799c8b6c2de2
            label6.Text = ukupno.ToString();
            label7.Text = prisutni.ToString();
            label8.Text = udomljeni.ToString();
            label9.Text = prosjecnaDob;
            label10.Text = string.Join(", ", poVrstama);
        }
    }
}
