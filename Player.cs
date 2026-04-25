using System;
using System.Collections.Generic;
using System.Text;

namespace Clase4Ejercicio2
{
    internal class Player
    {
        private int life;
        private int damage;
        private bool alive = true;

        public Player(int life, int damage)
        {
            this.life = life;
            this.damage = damage;
        }

        public int Attack()
        {
            return damage;
        }

        public int Damage(int damage)
        {
            life -= damage;
            return life;
        }

        public int Life()
        {
            return life;
        }

        public bool Killer()
        {
            if (life <= 0)
            {
                alive = false;
            }
            return alive;
        }
    }
}