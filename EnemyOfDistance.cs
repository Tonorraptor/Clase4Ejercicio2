using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Clase4Ejercicio2
{
    internal class EnemyOfDistance : Enemy
    {
        private int bullet;
        public EnemyOfDistance(string name, int life, int damage, bool alive, int bullet) : base("Enemigo Rango", 20, 5, alive)
        {
            this.bullet = bullet;
        }
        public override int Life()
        {
            return life;
        }

        public override int Attack()
        {
            return damage;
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
        public virtual int Bullets()
        {
            return bullet;
        }
    }
}
