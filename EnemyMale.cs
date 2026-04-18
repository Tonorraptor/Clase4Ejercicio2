using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Clase4Ejercicio2
{
    internal class EnemyMale : Enemy
    {
        public EnemyMale(string name, int life, int damage, bool alive) : base("Enemigo mele", 10, 2, alive)
        {
        }
        public override int Attack()
        {
            return damage;
        }
        public override int Life()
        {
            return life;
        }
        public override int Damage(int damage)
        {
            life -= damage;
            return life;
        }
        public override string Name()
        {
            return name;
        }
        public override bool Killer()
        {
            if (life <= 0)
            {
                alive = false;
            }
            return alive;
        }
    }
}
