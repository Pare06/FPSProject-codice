using System;

[AttributeUsage(AttributeTargets.Method)]
public class TerminalCommandAttribute : Attribute
{
	public string CommandName { get; }

	public TerminalCommandAttribute(string commandName)
    {
        CommandName = commandName;
    }
}