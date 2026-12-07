using System.Text.RegularExpressions;
using AdventOfCode.Year2015.Day07;
using Common;
using Serilog;

namespace AdventOfCode.Year2015;

public class Day07Part1 : BaseProblemWithInput, IProblemWithLogger
{
    private List<Node> _circuit = [];

    protected override long GetAnswerInner()
    {
        var linesAsSpan = Input!.AsSpan();

        var start = 0;
        
        for (var i = 0; i < linesAsSpan.Length; i++)
        {
            if (linesAsSpan[i] == '\n')
            {
                var opRange = new Range(start, i);
                for (var j = opRange.Start.Value; j < opRange.End.Value; j++)
                {
                    if (linesAsSpan[j] == '-')
                    {
                        var leftRange = new Range(opRange.Start.Value, j - 1);
                        var left = linesAsSpan[leftRange].ToString();
                        var rightRange = new Range(j + 3, opRange.End.Value);
                        var right = linesAsSpan[rightRange].ToString();
                    }
                }
                start = i + 1;
            }
        }

        return -1;
    }

    class Node(string name, Expr expr)
    {
        public List<Node> ConnectedTo { get; } = [];
    }
    
    public override string Title => "Some Assembly Required";
    public override string Url => "https://adventofcode.com/2015/day/7";
    public ILogger? Logger { get; set; }
}
