using System;

public interface ISprintInput
{
    event Action<bool> OnSprint;
}