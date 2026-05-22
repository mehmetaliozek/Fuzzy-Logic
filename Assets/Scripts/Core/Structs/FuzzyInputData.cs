public struct FuzzyInputData
{
    public float health;
    public float ammo;
    public float accuracy;
    public float turn;

    public FuzzyInputData(float health, float ammo, float accuracy, float turn)
    {
        this.health = health;
        this.ammo = ammo;
        this.accuracy = accuracy;
        this.turn = turn;
    }
}