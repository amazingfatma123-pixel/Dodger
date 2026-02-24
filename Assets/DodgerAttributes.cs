using Unity.VisualScripting;
using UnityEngine;

public class DodgerAttributes
{
    [SerializeField] private int currHealth;
    [SerializeField] private int maxHealth;
    [SerializeField] private int currScore;

//constructer 
public DodgerAttributes (int currHealth, int maxHealth, int currScore)
    {
         this.currHealth = currHealth;
         this.maxHealth = maxHealth;
         this.currScore = currScore;
    }

    public int getCurrHealth()
    {
        return currHealth;
    }

    public int getMaxHealth()

    {
        return maxHealth;
    }

    public int getCurrScore()

    {
        return currScore;
    }

     public void setCurrHealth(int currHealth)
    {
        this.currHealth = currHealth;
    }

    public void setMaxHealth(int maxHealth)
    {
        this.maxHealth = maxHealth;
    }

    public void setCurrScore(int currScore)
    {
        this.currScore = currScore;
    }
}

