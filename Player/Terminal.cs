using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;

public class Terminal : MonoBehaviour
{
    public TextMeshPro terminalText;

    public bool isReadonly = false;

    private delegate void TerminalCommand(string[] args);

    private readonly Dictionary<string, TerminalCommand> commands = new();
    private string currentLine = string.Empty;
    private bool writeable = false; // non è !isReadonly, è solo per evitare che metta E appena lo apro :sob:

    void Start()
    {
        if (!isReadonly)
        {
            foreach (var method in GetType().GetMethods(BindingFlags.NonPublic | BindingFlags.Instance).Where(m => m.GetCustomAttribute<TerminalCommandAttribute>() != null))
            {
                commands[method.GetCustomAttribute<TerminalCommandAttribute>().CommandName] = (TerminalCommand) Delegate.CreateDelegate(typeof(TerminalCommand), this, method);
            }
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Instances.PlayerManager.canMove = true;
            currentLine = string.Empty;
            terminalText.text = string.Empty;
            transform.parent.gameObject.SetActive(false);
            Instances.PlayerManager.onTerminal = false;
            writeable = false;
            return;
        }

        if (!isReadonly)
        {
            string input = Input.inputString;
            foreach (char c in input)
            {
                if (!writeable)
                {
                    writeable = true;
                    return;
                }

                if (char.IsLetterOrDigit(c) || c == ' ')
                {
                    currentLine += c;
                    terminalText.text += c;
                }

                switch (c)
                {
                    case '\b':
                        if (currentLine.Length != 0)
                        {
                            currentLine = currentLine[..^1];
                            terminalText.text = terminalText.text[..^1];
                        }
                        break;
                    case '\n' or '\r':
                        terminalText.text += '\n';
                        RunCommand(currentLine);
                        terminalText.text += "> ";
                        currentLine = string.Empty;
                        break;
                }
            }
        }
    }

    private void RunCommand(string line)
    {
        string[] splits = line.Split(' ');
        if (splits.Length == 0) return;

        string cmdName = splits[0];
        string[] args = splits[1..];

        if (commands.TryGetValue(cmdName, out var command))
        {
            command(args);
        }
    }

    [TerminalCommand("puppa")]
    private void Puppa(string[] args)
    {
        terminalText.text += "melo!\n";
    }

    [TerminalCommand("seed")]
    private void SetSeed(string[] args)
    {
        if (args.Length == 0 || !int.TryParse(args[0], out int seed))
        {
            terminalText.text += "seed <seed>\n";
            return;
        }

        GameManager.Seed = seed;
        terminalText.text += "OK\n"; // boh mi garba e mi dà l'idea di qualche oggetto pericoloso e goofy non farti domande
    }
}
