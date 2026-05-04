using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_7_2
{
    abstract class Animal
    {
        protected string Name;
        protected double Weight;
        protected string Locate;

        public Animal(string Name, double Weight, string Locate)
        {
            this.Name = Name;
            this.Weight = Weight;
            this.Locate = Locate;
        }
        public abstract string PrintInfo();
    }
    class Mammal : Animal
    {
        bool EatsGrass;
        bool EatsMeat;
        double Temperature;

        public Mammal(string Name, double Weight, string Locate, bool EatsGrass, bool EatsMeat, double Temperature) : base(Name, Weight, Locate)
        {
            this.EatsGrass = EatsGrass;
            this.EatsMeat = EatsMeat;
            this.Temperature = Temperature;
        }
        public override string PrintInfo()
        {
            return $"[Ссавець] \n   Назва: {Name}, Вага: {Weight} кг, Місце: {Locate}\n" +
                   $"   Їсть траву: {(EatsGrass ? "Так" : "Ні")}, Їсть м'ясо: {(EatsMeat ? "Так" : "Ні")}, Температура тіла: {Temperature}°C\n";
        }
    }

    class Fish : Animal
    {
        protected bool IsMarine;

        public Fish(string name, double weight, string locate, bool isMarine) : base(name, weight, locate)
        {
            this.IsMarine = isMarine;
        }

        public override string PrintInfo()
        {
            string waterType = IsMarine ? "Морська" : "Прісноводна";
            return $"[Риба] \n   Назва: {Name}, Вага: {Weight} кг, Місце: {Locate}\n" +
                   $"   Тип водойми: {waterType}\n";
        }
    }


    class Bird : Animal
    {
        protected bool IsWild;
        protected bool IsMigratory;

        public Bird(string name, double weight, string locate, bool isWild, bool isMigratory) : base(name, weight, locate)
        {
            this.IsWild = isWild;
            this.IsMigratory = isMigratory;
        }

        public override string PrintInfo()
        {
            string birdType = IsWild ? "Дика" : "Домашня";
            string migratoryType = IsMigratory ? "Перелітна" : "Осіла";
            return $"[Птах] \n   Назва: {Name}, Вага: {Weight} кг, Місце: {Locate}\n" +
                   $"   Тип: {birdType}, Перелітність: {migratoryType}\n";
        }
    }
}
