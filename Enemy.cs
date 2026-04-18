using System;
using System.Collections.Generic;
using System.Text;

namespace Clase4Ejercicio2
{
    internal class Enemy
    {
        protected string name;
        protected int life;
        protected int damage;
        protected bool alive = true;

        public Enemy(string name, int life, int damage, bool alive)
        {
            this.name = name;
            this.life = life;
            this.damage = damage;
            this.alive = alive;
        }
        public virtual int Damage(int damage)
        {
            return 0;
        }
        public virtual int Attack()
        {
            return 0;
        }
        public virtual int Life()
        {
            return 0;
        }
        public virtual string Name()
        {
            return name;
        }
        public virtual bool Killer()
        {
            return alive;
        }
    }
}
