public enum EffectStackType
{
    // Cannot be stacked
    None,              

    // Refresh the duration when same id added
    RefreshDuration,   

    // stack the value when same id added
    StackValue,       

    // stack the status duration when same id added
    StackDuration      
}

public enum StatusEffectCategory
{
    // Increase character status
    Buff,
    
    // Reduce character status
    Debuff,
    Neutral
}