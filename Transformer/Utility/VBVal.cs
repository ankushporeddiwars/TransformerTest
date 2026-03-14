using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transformer.Utility
{
    public static class VBVal
    {
            public static double Val(string inputStr)
            {
                if (string.IsNullOrEmpty(inputStr)) return 0.0;

                int length = inputStr.Length;
                int i = 0;

                // 1. Skip Whitespace
                while (i < length)
                {
                    char c = inputStr[i];
                    if (c != '\t' && c != '\n' && c != '\r' && c != ' ' && c != '\u3000') break;
                    i++;
                }

                if (i >= length) return 0.0;

                // 2. Handle Hex or Octal prefixes (&H or &O)
                if (inputStr[i] == '&')
                {
                    // You would need to implement HexOrOctValue logic here or skip it
                    return 0.0;
                }

                bool hasDecimal = false;
                bool hasExponent = false;
                bool isNegative = false;
                double result = 0.0;
                double exponentValue = 0.0;

                // 3. Handle Sign
                if (inputStr[i] == '-')
                {
                    isNegative = true;
                    i++;
                }
                else if (inputStr[i] == '+')
                {
                    i++;
                }

                int totalDigits = 0;
                int decimalPlace = 0;

                // 4. Main Parsing Loop
                while (i < length)
                {
                    char c = inputStr[i];
                    if (char.IsDigit(c))
                    {
                        result = result * 10.0 + (double)(c - '0'); // ASCII offset
                        i++;
                        totalDigits++;
                    }
                    else if (c == '.' && !hasDecimal)
                    {
                        hasDecimal = true;
                        decimalPlace = totalDigits;
                        i++;
                    }
                    else if (c == ' ' || c == '\t' || c == '\r' || c == '\n')
                    {
                        i++; // Skip inner spaces just like VB's Val
                    }
                    else if ("EeDd".Contains(c))
                    {
                        hasExponent = true;
                        i++;
                        break;
                    }
                    else
                    {
                        break; // Stop at first unrecognized character (e.g., the '(' in "(NOR)")
                    }
                }

                // 5. Handle Decimal Adjustment
                int fractionalDigits = hasDecimal ? (totalDigits - decimalPlace) : 0;

                // 6. Handle Exponent (Scientific Notation)
                if (hasExponent)
                {
                    bool expSignSeen = false;
                    bool expNegative = false;
                    while (i < length)
                    {
                        char c = inputStr[i];
                        if (char.IsDigit(c))
                        {
                            exponentValue = exponentValue * 10.0 + (double)(c - '0');
                        }
                        else if (c == '-' && !expSignSeen)
                        {
                            expNegative = true;
                            expSignSeen = true;
                        }
                        else if (c == '+' && !expSignSeen)
                        {
                            expSignSeen = true;
                        }
                        else if (c == ' ' || c == '\t' || c == '\r' || c == '\n')
                        {
                            // skip
                        }
                        else break;
                        i++;
                    }

                    if (expNegative) result *= Math.Pow(10.0, -(exponentValue + fractionalDigits));
                    else result *= Math.Pow(10.0, exponentValue - fractionalDigits);
                }
                else if (hasDecimal && fractionalDigits != 0)
                {
                    result /= Math.Pow(10.0, fractionalDigits);
                }

                if (double.IsInfinity(result)) throw new OverflowException("Value was too large.");

                return isNegative ? -result : result;
            }
    }
}
