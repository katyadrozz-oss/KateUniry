using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private int coins = 0;
    private int health = 100;
    private int XP = 0;
    private int cristals = 0;
    public void AddCoin()
    {
        coins++;
        print("Coin = ");
        print(coins);
    }
    public void AddXP()
    {
        XP++;
        print("XP = ");
        print(XP);
    }
    public void AddCristal()
    {
        cristals++;
        print("Cristal = ");
        print(cristals);
    }
    public void AddHealth(int newHealth)
    {
        health += newHealth;
        if (health > 100)
        {
            health=100;
        }

        print("Health = ");
        print(health);
    }

    public void TakeDamageHealth(int damage)
    {
        health -= damage;
        if (health<0)
        {
            print("Game Over");
        }
        print(health);
    }
}
