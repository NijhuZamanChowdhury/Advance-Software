using System;

namespace Game
{
    public class Enemy : IChallenge
    {
        public string Description { get; private set; }
        public bool IsCompleted { get; private set; }
        
        private string enemyName;
        private int health;
        private int maxHealth;
        private int attackPower;
        private Random random;
        
        public Enemy(string enemyName, int health, int attackPower = 15)
        {
            this.enemyName = enemyName;
            this.health = health;
            this.maxHealth = health;
            this.attackPower = attackPower;
            this.random = new Random();
            Description = $"Enemy: {enemyName} (HP: {health})";
        }
        
        public Result Attempt(string input, IPlayer player)
        {
            if (IsCompleted)
            {
                return new Result
                {
                    Success = true,
                    Message = $"{enemyName} is already defeated!"
                };
            }
            
            int playerDamage = random.Next(15, 31);
            health -= playerDamage;
            
            string message = $"You strike {enemyName} for {playerDamage} damage! ";
            
            if (health <= 0)
            {
                IsCompleted = true;
                health = 0;
                message += $"{enemyName} is defeated!";
                return new Result
                {
                    Success = true,
                    Message = message
                };
            }
            
            message += $"{enemyName} HP: {health}/{maxHealth}\n";
            
            int enemyDamage = random.Next(attackPower - 5, attackPower + 5);
            message += $"{enemyName} strikes back for {enemyDamage} damage!";
            
            return new Result
            {
                Success = false,
                Message = message,
                Damage = enemyDamage
            };
        }
    }
}