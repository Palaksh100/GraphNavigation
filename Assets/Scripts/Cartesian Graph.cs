using UnityEngine;
using TMPro;
using Mathos.Parser;
using System;

public class CartesianGraph : MonoBehaviour
{
    public LineRenderer plotLine;
    public int resolution = 100;
    public TMP_Text constant_box;

    MathParser CreateParser()
    {
        MathParser parser = new MathParser();
        parser.LocalFunctions["sin"] = args => (double)Mathf.Sin((float)args[0]);
        parser.LocalFunctions["cos"] = args => (double)Mathf.Cos((float)args[0]);
        parser.LocalFunctions["tan"] = args => (double)Mathf.Tan((float)args[0]);
        parser.LocalFunctions["asin"] = args => (double)Mathf.Asin((float)args[0]);
        parser.LocalFunctions["acos"] = args => (double)Mathf.Acos((float)args[0]);
        parser.LocalFunctions["atan"] = args => (double)Mathf.Atan((float)args[0]);

        parser.LocalFunctions["exp"] = args => (double)Mathf.Exp((float)args[0]);
        parser.LocalFunctions["ln"] = args => (double)Mathf.Log((float)args[0]);
        parser.LocalFunctions["log"] = args => (double)Mathf.Log10((float)args[0]);

        parser.LocalFunctions["sqrt"] = args => (double)Mathf.Sqrt((float)args[0]);
        parser.LocalFunctions["cbrt"] = args => (double)Mathf.Pow((float)args[0], 1f / 3f);

        parser.LocalFunctions["abs"] = args => (double)Mathf.Abs((float)args[0]);
        parser.LocalFunctions["round"] = args => (double)Mathf.Round((float)args[0]);
        parser.LocalFunctions["floor"] = args => (double)Mathf.Floor((float)args[0]);
        parser.LocalFunctions["ceil"] = args => (double)Mathf.Ceil((float)args[0]);

        parser.LocalFunctions["pow"] = args => (double)Mathf.Pow((float)args[0], (float)args[1]);
        parser.LocalFunctions["max"] = args => (double)Mathf.Max((float)args[0], (float)args[1]);
        parser.LocalFunctions["min"] = args => (double)Mathf.Min((float)args[0], (float)args[1]);

        parser.LocalVariables["π"] = Mathf.PI;
        parser.LocalVariables["e"] = Mathf.Exp(1);
        return parser;
    }

    public void OnInputChanged(string newText)
    {
        AutoPlot(newText);
        if (newText.Length > 0) plotLine.enabled = true;
        else plotLine.enabled = false;
    }

    void AutoPlot(string expression)
    {
        var func = CreateFunction(expression);
        if (func != null)
        {
            PlotFunction(func, GameManager.Instance.current_x, GameManager.Instance.target_x);
        }
    }
    string FixUnaryMinus(string expression)
    {
        string result = "";
        for (int i = 0; i < expression.Length; i++)
        {
            char c = expression[i];
            if ((c == '-') && ((i == 0) || (expression[i - 1] == '(') || (expression[i - 1] == ','))) result += "0-";
            else result += c;
        }
        return result;
    }

    public Func<float, float> CreateFunction(string expression)
    {
        string exp = FixUnaryMinus(expression);
        return (float x) =>
        {
            try
            {
                MathParser parser = CreateParser();
                parser.LocalVariables["x"] = x;
                float baseValue = (float)parser.Parse(exp);

                parser.LocalVariables["x"] = GameManager.Instance.current_x;
                float fx0 = (float)parser.Parse(exp);
                float offset = GameManager.Instance.current_y - fx0;
                constant_box.text = (offset == 0f) ? "" : ((Mathf.Abs(offset) >= 1e3f || Mathf.Abs(offset) < 1e-2f) ? offset.ToString("+0.##E+0;-0.##E+0") : offset.ToString("+0.##;-0.##"));
                return baseValue + offset;

            }
            catch
            {
                constant_box.text = "";
                return -200f;
            }
        };
    }

    public Vector3[] SampleFunction(Func<float, float> f, float x_min, float x_max, int resolution)
    {
        Vector3[] points = new Vector3[resolution];
        float step = (x_max - x_min) / (resolution - 1);

        for (int i = 0; i < resolution; i++)
        {   
            float x = x_min + step * i;
            float y = f(x);

            if (float.IsNaN(y) || float.IsInfinity(y) || Mathf.Abs(y) > 1e4f)
                y = -200f;

            points[i] = new Vector3(x, y, 0);
        }

        return points;
    }
    
    void PlotFunction(Func<float, float> f, float x_min, float x_max)
    {
        Vector3[] points = SampleFunction(f, x_min, x_max, resolution);
        plotLine.startWidth = plotLine.endWidth = 0.1f;
        plotLine.positionCount = points.Length;
        plotLine.SetPositions(points);
    }
}
