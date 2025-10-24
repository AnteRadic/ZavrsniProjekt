using System.Collections.Generic;
using System.ComponentModel;

namespace WindowsFormsApp1
{
    public class Animal
    {
        public string Name { get; set; }
        public string Vrsta { get; set; }
        public string Pasmina { get; set; }
        public string Spol { get; set; }
        public int Dob { get; set; }
        public bool Cjepljen { get; set; }
        public bool Kastriran { get; set; }
        public string Napomena { get; set; }

        // store selected image file path (optional)
        public string ImagePath { get; set; }

        public override string ToString() => $"{Name} ({Vrsta}, {Pasmina})";
    }

    public static class AnimalData
    {
        // Observable collection so all forms see additions/removals immediately.
        public static BindingList<Animal> Animals { get; } = new BindingList<Animal>
        {
            // Preload animals that have resource images so Form3 shows them immediately.
            new Animal
            {
                Name = "Maza",
                Vrsta = "Maèka",
                Pasmina = "Nepoznata",
                Spol = "Ž",
                Dob = 2,
                Cjepljen = true,
                Kastriran = false,
                Napomena = "",
                ImagePath = null // fallback in Form3 will show Properties.Resources.maza
            },
            new Animal
            {
                Name = "Mau",
                Vrsta = "Pas",
                Pasmina = "Nepoznata",
                Spol = "M",
                Dob = 3,
                Cjepljen = false,
                Kastriran = true,
                Napomena = "",
                ImagePath = null // fallback in Form3 will show Properties.Resources.mau
            }
        };
    }
}