using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ptc.Core.Mcp;

/// <summary>
/// Mathcad Prime expression text -> S-expression used by the live equation
/// editor (IEquationControl.EquationSExpression).  The grammar covers the
/// arithmetic, comparison and function-call forms an agent needs for
/// worksheet authoring; unit mode labels identifiers as units for result
/// scaling expressions.
/// </summary>
internal static class MathExpr
{
	public static string ToSExpression(string expression, bool unitLabels = false)
	{
		ExprNode node = Parse(expression);
		return node.ToSExpr(unitLabels);
	}

	public static string ToDefinitionSExpression(string name, string expression, string units)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new McpToolException("name is required");
		}
		if (string.IsNullOrWhiteSpace(expression))
		{
			throw new McpToolException("expression is required");
		}
		string trimmedName = name.Trim();
		string lhs;
		int open = trimmedName.IndexOf('(');
		if (open >= 0)
		{
			if (!trimmedName.EndsWith(")", StringComparison.Ordinal))
			{
				throw new McpToolException("function definition name must look like f(x) or f(x, y)");
			}
			string functionName = trimmedName.Substring(0, open).Trim();
			if (!IsIdentifier(functionName))
			{
				throw new McpToolException("invalid function name '" + functionName + "'");
			}
			string argText = trimmedName.Substring(open + 1, trimmedName.Length - open - 2);
			List<string> args = new List<string>();
			if (argText.Trim().Length > 0)
			{
				foreach (string part in argText.Split(','))
				{
					string arg = part.Trim();
					if (!IsIdentifier(arg))
					{
						throw new McpToolException("invalid function argument '" + arg + "'");
					}
					args.Add(arg);
				}
			}
			lhs = "(@FUNCTION " + IdentifierAtom(functionName, unitLabels: false) + " (@ARGS " + BuildArguments(args) + "))";
		}
		else
		{
			if (!IsIdentifier(trimmedName))
			{
				throw new McpToolException("invalid definition name '" + trimmedName + "'");
			}
			lhs = IdentifierAtom(trimmedName, unitLabels: false);
		}
		string rhs = Parse(expression).ToSExpr(unitLabels: false);
		if (!string.IsNullOrWhiteSpace(units))
		{
			string unitSexp = Parse(units).ToSExpr(unitLabels: true);
			rhs = "(* " + rhs + " " + unitSexp + ")";
		}
		return "(:= " + lhs + " " + rhs + ")";
	}

	public static string ToEvaluationSExpression(string expression, string units)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			throw new McpToolException("expression is required");
		}
		string e = Parse(expression).ToSExpr(unitLabels: false);
		return "(= " + e + ")";
	}

	public static string UnitsSExpression(string units)
	{
		if (string.IsNullOrWhiteSpace(units))
		{
			return "";
		}
		return Parse(units).ToSExpr(unitLabels: true);
	}

	// ------------------------------------------------------------------ construct builders

	public static string ToMatrixDefinitionSExpression(string name, double[][] rows)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new McpToolException("name is required");
		}
		string trimmedName = name.Trim();
		if (!IsIdentifier(trimmedName))
		{
			throw new McpToolException("invalid matrix name '" + trimmedName + "'");
		}
		if (rows == null || rows.Length == 0)
		{
			throw new McpToolException("values must be a non-empty 2D array");
		}
		int cols = rows[0]?.Length ?? 0;
		if (cols == 0)
		{
			throw new McpToolException("values must be a non-empty 2D array");
		}
		StringBuilder cells = new StringBuilder();
		for (int r = 0; r < rows.Length; r++)
		{
			if (rows[r] == null || rows[r].Length != cols)
			{
				throw new McpToolException("all matrix rows must have the same length");
			}
			for (int c = 0; c < cols; c++)
			{
				double value = rows[r][c];
				if (!double.IsFinite(value))
				{
					throw new McpToolException($"values[{r}][{c}] must be a finite number");
				}
				cells.Append(' ').Append(NumberSExpression(value));
			}
		}
		string matrix = "(@MATRIX " + rows.Length.ToString(CultureInfo.InvariantCulture) + " " +
			cols.ToString(CultureInfo.InvariantCulture) + cells + ")";
		return "(:= " + trimmedName + " " + matrix + ")";
	}

	public static string ToRangeDefinitionSExpression(string name, string start, string end, string step)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new McpToolException("name is required");
		}
		string trimmedName = name.Trim();
		if (!IsIdentifier(trimmedName))
		{
			throw new McpToolException("invalid range name '" + trimmedName + "'");
		}
		string startSexpr = ParseRequired(start, "start").ToSExpr(unitLabels: false);
		string endSexpr = ParseRequired(end, "end").ToSExpr(unitLabels: false);
		if (string.IsNullOrWhiteSpace(step))
		{
			return "(:= " + trimmedName + " (@RANGE " + startSexpr + " " + endSexpr + "))";
		}
		// STEPRANGE stores the first value, the second value (start + step) and the upper bound.
		string stepSexpr = Parse(step).ToSExpr(unitLabels: false);
		string secondSexpr = "(+ " + startSexpr + " " + stepSexpr + ")";
		return "(:= " + trimmedName + " (@STEPRANGE " + startSexpr + " " + secondSexpr + " " + endSexpr + "))";
	}

	public static string ToDerivativeEvaluationSExpression(string expression, string variable, int order)
	{
		string body = ParseRequired(expression, "expression").ToSExpr(unitLabels: false);
		string var = RequireIdentifier(variable, "variable");
		string degree = order > 0
			? order.ToString(CultureInfo.InvariantCulture)
			: "@PLACEHOLDER";
		if (order < 0 || order > 20)
		{
			throw new McpToolException("order must be an integer between 1 and 20");
		}
		return "(= (@DERIV " + var + " " + degree + " " + body + "))";
	}

	public static string ToIntegralEvaluationSExpression(string expression, string variable, string lower, string upper)
	{
		string body = ParseRequired(expression, "expression").ToSExpr(unitLabels: false);
		string var = RequireIdentifier(variable, "variable");
		bool hasLower = !string.IsNullOrWhiteSpace(lower);
		bool hasUpper = !string.IsNullOrWhiteSpace(upper);
		if (hasLower != hasUpper)
		{
			throw new McpToolException("both lower and upper are required for a definite integral; omit both for an indefinite integral");
		}
		string lowerSexpr = hasLower ? Parse(lower).ToSExpr(unitLabels: false) : "@PLACEHOLDER";
		string upperSexpr = hasUpper ? Parse(upper).ToSExpr(unitLabels: false) : "@PLACEHOLDER";
		if (!hasLower)
		{
			// Prime rejects numeric evaluation of an indefinite integral; it is a symbolic result.
			return "(@SYM_EVAL (@INTEGRAL " + lowerSexpr + " " + upperSexpr + " " + body + " " + var + "))";
		}
		return "(= (@INTEGRAL " + lowerSexpr + " " + upperSexpr + " " + body + " " + var + "))";
	}

	public static string ToSumEvaluationSExpression(string expression, string variable, string lower, string upper, bool product)
	{
		string body = ParseRequired(expression, "expression").ToSExpr(unitLabels: false);
		string var = RequireIdentifier(variable, "variable");
		string lowerSexpr = ParseRequired(lower, "lower").ToSExpr(unitLabels: false);
		string upperSexpr = ParseRequired(upper, "upper").ToSExpr(unitLabels: false);
		string head = product ? "@PRODUCT" : "@SUM";
		return "(= (" + head + " (@IS " + var + " " + lowerSexpr + ") " + upperSexpr + " " + body + "))";
	}

	public static string ToLimitEvaluationSExpression(string expression, string variable, string approach, string side)
	{
		string body = ParseRequired(expression, "expression").ToSExpr(unitLabels: false);
		string var = RequireIdentifier(variable, "variable");
		string approachSexpr = ParseRequired(approach, "approach").ToSExpr(unitLabels: false);
		string sideAtom;
		string normalizedSide = (side ?? "").Trim().ToLowerInvariant();
		switch (normalizedSide)
		{
		case "":
		case "two":
		case "twosided":
		case "two-sided":
		case "both":
		case "@two_sided":
			sideAtom = "@TWO_SIDED";
			break;
		case "-":
		case "left":
		case "lefthand":
		case "left-hand":
		case "fromleft":
		case "@left_hand":
			sideAtom = "@LEFT_HAND";
			break;
		case "+":
		case "right":
		case "righthand":
		case "right-hand":
		case "fromright":
		case "@right_hand":
			sideAtom = "@RIGHT_HAND";
			break;
		default:
			throw new McpToolException("side must be two, left (-) or right (+)");
		}
		// Numeric evaluation of a limit is rejected by Prime ("only evaluated symbolically"),
		// so the region is a symbolic evaluation of the limit operator.
		return "(@SYM_EVAL (@LIMIT " + var + " " + approachSexpr + " " + sideAtom + " " + body + "))";
	}

	public static string ToSymbolicEvaluationSExpression(string expression, IList<string> keywords)
	{
		string body = ParseRequired(expression, "expression").ToSExpr(unitLabels: false);
		if (keywords == null || keywords.Count == 0)
		{
			return "(@SYM_EVAL " + body + ")";
		}
		StringBuilder stack = new StringBuilder("(@KW_STACK");
		for (int i = 0; i < keywords.Count; i++)
		{
			string keyword = (keywords[i] ?? "").Trim();
			if (!IsIdentifier(keyword))
			{
				throw new McpToolException("invalid symbolic keyword '" + keyword + "'");
			}
			// Bare keyword atoms are wrapped with the KEYWORD label by the equation editor;
			// an explicit (@LABEL KEYWORD ...) node is rejected by the symbolic engine.
			stack.Append(' ').Append(keyword);
		}
		stack.Append(')');
		return "(@SYM_EVAL " + body + " " + stack + ")";
	}

	public static string ToConstraintSExpression(string expression)
	{
		if (string.IsNullOrWhiteSpace(expression))
		{
			throw new McpToolException("constraint expression is required");
		}
		ExprNode node = Parse(expression);
		while (node is GroupNode group)
		{
			node = group.Inner;
		}
		if (node is not BinaryNode binary)
		{
			throw new McpToolException("constraint '" + expression.Trim() + "' must be a relation (=, <, >, <=, >=, !=)");
		}
		switch (binary.Op)
		{
		case "@EQ":
		case "@NEQ":
		case "<":
		case ">":
		case "@LEQ":
		case "@GEQ":
			return binary.ToSExpr(unitLabels: false);
		default:
			throw new McpToolException("constraint '" + expression.Trim() + "' must be a relation (=, <, >, <=, >=, !=)");
		}
	}

	public static string ToSolverEvaluationSExpression(string solver, IList<string> variables)
	{
		if (variables == null || variables.Count == 0)
		{
			throw new McpToolException("find must list at least one variable");
		}
		string solverName = string.IsNullOrWhiteSpace(solver) ? "find" : solver.Trim();
		if (!IsIdentifier(solverName))
		{
			throw new McpToolException("invalid solver name '" + solverName + "'");
		}
		string sep = null;
		for (int i = 0; i < variables.Count; i++)
		{
			string name = RequireIdentifier(variables[i], "find variable");
			sep = sep == null ? name : "(@SEP " + sep + " " + name + ")";
		}
		return "(= (@APPLY (@LABEL KEYWORD " + solverName + ") (@ARGS " + sep + ")))";
	}

	public static string ValidateRawSExpression(string sexpr)
	{
		if (string.IsNullOrWhiteSpace(sexpr))
		{
			throw new McpToolException("sexpr is required");
		}
		string trimmed = sexpr.Trim();
		if (trimmed.Length > 100000)
		{
			throw new McpToolException("sexpr is too long (limit 100000 characters)");
		}
		int depth = 0;
		bool inString = false;
		for (int i = 0; i < trimmed.Length; i++)
		{
			char c = trimmed[i];
			if (inString)
			{
				if (c == '\\')
				{
					if (i + 1 >= trimmed.Length)
					{
						throw new McpToolException("malformed s-expression: trailing backslash in string");
					}
					i++;
				}
				else if (c == '"')
				{
					inString = false;
				}
				continue;
			}
			switch (c)
			{
			case '"':
				inString = true;
				break;
			case '(':
				depth++;
				break;
			case ')':
				depth--;
				if (depth < 0)
				{
					throw new McpToolException("malformed s-expression: unexpected ')'");
				}
				break;
			}
		}
		if (inString)
		{
			throw new McpToolException("malformed s-expression: unterminated string");
		}
		if (depth != 0)
		{
			throw new McpToolException("malformed s-expression: unbalanced parentheses");
		}
		return trimmed;
	}

	public static string ExtractSymbolicResult(string sexpr)
	{
		if (string.IsNullOrWhiteSpace(sexpr))
		{
			return "";
		}
		try
		{
			int index = 0;
			SNode root = ParseSNode(sexpr, ref index);
			if (root == null || !root.IsList || root.List.Count < 4)
			{
				return "";
			}
			SNode head = root.List[0];
			if (head.IsList || head.Atom != "@SYM_EVAL")
			{
				return "";
			}
			SNode resultNode = root.List[3];
			if (!resultNode.IsList && (resultNode.Atom == "@RESULT" || resultNode.Atom == "@PLACEHOLDER"))
			{
				return "";
			}
			if (resultNode.IsList && resultNode.List.Count > 0 && !resultNode.List[0].IsList &&
				(resultNode.List[0].Atom == "@RESULT" || resultNode.List[0].Atom == "@PLACEHOLDER"))
			{
				return "";
			}
			return Render(resultNode, 0).Trim();
		}
		catch (Exception)
		{
			return "";
		}
	}

	private static ExprNode ParseRequired(string text, string what)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new McpToolException(what + " is required");
		}
		return Parse(text);
	}

	private static string RequireIdentifier(string text, string what)
	{
		string trimmed = (text ?? "").Trim();
		if (!IsIdentifier(trimmed))
		{
			throw new McpToolException("invalid " + what + " '" + trimmed + "'");
		}
		return trimmed;
	}

	private static string NumberSExpression(double value)
	{
		if (value < 0)
		{
			return "(@NEG " + FormatNumber(-value) + ")";
		}
		return FormatNumber(value);
	}

	public static bool IsIdentifier(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (!(char.IsLetter(text[0]) || text[0] == '_'))
		{
			return false;
		}
		for (int i = 1; i < text.Length; i++)
		{
			char c = text[i];
			if (!(char.IsLetterOrDigit(c) || c == '_' || c == '\''))
			{
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Distinct identifiers referenced by an expression, in order of first use.
	/// Never throws: unparsable text yields an empty list.
	/// </summary>
	public static List<string> ExtractIdentifiers(string expression)
	{
		List<string> names = new List<string>();
		if (string.IsNullOrWhiteSpace(expression))
		{
			return names;
		}
		try
		{
			HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
			foreach (Token token in Tokenize(expression))
			{
				if (token.Kind != TokenKind.Identifier || token.IsKeyword("not"))
				{
					continue;
				}
				if (seen.Add(token.Text))
				{
					names.Add(token.Text);
				}
			}
		}
		catch (Exception)
		{
		}
		return names;
	}

	/// <summary>
	/// Name of the variable defined by a top-level definition s-expression
	/// ((:= name ...) / (@GLOBAL_DEF name ...)); LHS may be a plain identifier or
	/// (@LABEL VARIABLE name).  Function definitions (@FUNCTION ...) and anything
	/// else return null.
	/// </summary>
	public static string DefinedVariableName(string sexpr)
	{
		string name = DefinitionName(sexpr, out bool isFunction);
		return isFunction ? null : name;
	}

	/// <summary>
	/// Name defined by a top-level definition s-expression.  isFunction is true for
	/// (:= (@FUNCTION name (@ARGS ...)) ...).  Returns null when sexpr is not a definition.
	/// </summary>
	public static string DefinitionName(string sexpr, out bool isFunction)
	{
		isFunction = false;
		if (string.IsNullOrWhiteSpace(sexpr))
		{
			return null;
		}
		try
		{
			int index = 0;
			SNode root = ParseSNode(sexpr, ref index);
			if (root == null || !root.IsList || root.List.Count < 2 || root.List[0].IsList)
			{
				return null;
			}
			string head = root.List[0].Atom;
			if (head != ":=" && head != "@GLOBAL_DEF")
			{
				return null;
			}
			SNode lhs = root.List[1];
			if (!lhs.IsList)
			{
				return lhs.IsString ? null : lhs.Atom;
			}
			if (lhs.List.Count == 3 && !lhs.List[0].IsList && lhs.List[0].Atom == "@LABEL" &&
				!lhs.List[1].IsList && lhs.List[1].Atom == "VARIABLE" && !lhs.List[2].IsList)
			{
				return lhs.List[2].Atom;
			}
			if (lhs.List.Count >= 2 && !lhs.List[0].IsList && lhs.List[0].Atom == "@FUNCTION")
			{
				SNode fn = lhs.List[1];
				// The function name may itself be labelled: (@LABEL FUNCTION f).
				while (fn.IsList && fn.List.Count > 0)
				{
					fn = fn.List[fn.List.Count - 1];
				}
				if (fn.IsList || fn.IsString || string.IsNullOrEmpty(fn.Atom))
				{
					return null;
				}
				isFunction = true;
				return fn.Atom;
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	// ------------------------------------------------------------------ parser

	private static ExprNode Parse(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new McpToolException("expression is required");
		}
		string normalized = text
			.Replace('\u2212', '-')
			.Replace('\u00D7', '*')
			.Replace('\u22C5', '*')
			.Replace('\u00B7', '*')
			.Replace('\u00F7', '/')
			.Replace('\u2264', '<').Replace('\u2265', '>');
		List<Token> tokens = Tokenize(normalized);
		Parser parser = new Parser(tokens, text);
		ExprNode node = parser.ParseExpression();
		if (!parser.AtEnd)
		{
			throw new McpToolException("unexpected token '" + parser.CurrentText + "' in expression");
		}
		return node;
	}

	private sealed class Token
	{
		public TokenKind Kind;

		public string Text;

		public double Number;

		public bool IsKeyword(string keyword)
		{
			return Kind == TokenKind.Identifier && string.Equals(Text, keyword, StringComparison.OrdinalIgnoreCase);
		}
	}

	private enum TokenKind
	{
		Number,
		Identifier,
		Operator,
		LParen,
		RParen,
		Comma,
		End
	}

	private static List<Token> Tokenize(string text)
	{
		List<Token> tokens = new List<Token>();
		int i = 0;
		while (i < text.Length)
		{
			char c = text[i];
			if (char.IsWhiteSpace(c))
			{
				i++;
				continue;
			}
			if (char.IsDigit(c) || (c == '.' && i + 1 < text.Length && char.IsDigit(text[i + 1])))
			{
				int start = i;
				while (i < text.Length && char.IsDigit(text[i]))
				{
					i++;
				}
				if (i < text.Length && text[i] == '.')
				{
					i++;
					while (i < text.Length && char.IsDigit(text[i]))
					{
						i++;
					}
				}
				if (i < text.Length && (text[i] == 'e' || text[i] == 'E'))
				{
					int save = i;
					i++;
					if (i < text.Length && (text[i] == '+' || text[i] == '-'))
					{
						i++;
					}
					int digitsStart = i;
					while (i < text.Length && char.IsDigit(text[i]))
					{
						i++;
					}
					if (i == digitsStart)
					{
						i = save;
					}
				}
				string raw = text.Substring(start, i - start);
				if (!double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ||
					!double.IsFinite(value))
				{
					throw new McpToolException("invalid number '" + raw + "'");
				}
				tokens.Add(new Token { Kind = TokenKind.Number, Text = FormatNumber(value), Number = value });
				continue;
			}
			if (char.IsLetter(c) || c == '_')
			{
				int start = i;
				i++;
				while (i < text.Length)
				{
					char n = text[i];
					if (char.IsLetterOrDigit(n) || n == '_' || n == '\'')
					{
						i++;
					}
					else
					{
						break;
					}
				}
				string word = text.Substring(start, i - start);
				if (string.Equals(word, "and", StringComparison.OrdinalIgnoreCase) ||
					string.Equals(word, "or", StringComparison.OrdinalIgnoreCase) ||
					string.Equals(word, "xor", StringComparison.OrdinalIgnoreCase))
				{
					tokens.Add(new Token { Kind = TokenKind.Operator, Text = word.ToLowerInvariant() });
				}
				else
				{
					tokens.Add(new Token { Kind = TokenKind.Identifier, Text = word });
				}
				continue;
			}
			if (c == '(')
			{
				tokens.Add(new Token { Kind = TokenKind.LParen, Text = "(" });
				i++;
				continue;
			}
			if (c == ')')
			{
				tokens.Add(new Token { Kind = TokenKind.RParen, Text = ")" });
				i++;
				continue;
			}
			if (c == ',')
			{
				tokens.Add(new Token { Kind = TokenKind.Comma, Text = "," });
				i++;
				continue;
			}
			string two = i + 1 < text.Length ? text.Substring(i, 2) : "";
			switch (two)
			{
			case ":=":
			case "==":
			case "!=":
			case "<>":
			case "<=":
			case ">=":
			case "&&":
			case "||":
			case "**":
				tokens.Add(new Token { Kind = TokenKind.Operator, Text = two });
				i += 2;
				continue;
			}
			if ("+-*/^<>!=%".IndexOf(c) >= 0)
			{
				tokens.Add(new Token { Kind = TokenKind.Operator, Text = c.ToString() });
				i++;
				continue;
			}
			throw new McpToolException("unexpected character '" + c + "' in expression");
		}
		tokens.Add(new Token { Kind = TokenKind.End, Text = "" });
		return tokens;
	}

	private static string FormatNumber(double value)
	{
		if (value == 0)
		{
			return "0";
		}
		string s = value.ToString("R", CultureInfo.InvariantCulture);
		int e = s.IndexOfAny(new[] { 'e', 'E' });
		if (e >= 0)
		{
			string mantissa = s.Substring(0, e);
			string exponent = s.Substring(e + 1);
			if (exponent.Length > 0 && exponent[0] != '+' && exponent[0] != '-')
			{
				exponent = "+" + exponent;
			}
			return mantissa + "E" + exponent;
		}
		return s;
	}

	private sealed class Parser
	{
		private readonly List<Token> _tokens;

		private readonly string _source;

		private int _index;

		public Parser(List<Token> tokens, string source)
		{
			_tokens = tokens;
			_source = source;
		}

		public Token Current => _tokens[_index];

		public string CurrentText => Current?.Text ?? "";

		public bool AtEnd => Current.Kind == TokenKind.End;

		private bool IsOp(string op)
		{
			return Current.Kind == TokenKind.Operator && Current.Text == op;
		}

		private void Next()
		{
			if (_index < _tokens.Count - 1)
			{
				_index++;
			}
		}

		private void Expect(TokenKind kind, string what)
		{
			if (Current.Kind != kind)
			{
				throw new McpToolException("expected " + what + " but found '" + CurrentText + "' in '" + _source + "'");
			}
			Next();
		}

		public ExprNode ParseExpression()
		{
			return ParseComparison();
		}

		private ExprNode ParseComparison()
		{
			ExprNode left = ParseAdditive();
			while (true)
			{
				string op = null;
				if (Current.Kind == TokenKind.Operator)
				{
					switch (Current.Text)
					{
					case "=":
					case "==":
						op = "@EQ";
						break;
					case "!=":
					case "<>":
						op = "@NEQ";
						break;
					case "<":
						op = "<";
						break;
					case ">":
						op = ">";
						break;
					case "<=":
						op = "@LEQ";
						break;
					case ">=":
						op = "@GEQ";
						break;
					case "&&":
					case "and":
						op = "@AND";
						break;
					case "||":
					case "or":
						op = "@OR";
						break;
					case "xor":
						op = "@XOR";
						break;
					}
				}
				if (op == null)
				{
					break;
				}
				Next();
				ExprNode right = ParseAdditive();
				left = new BinaryNode(op, left, right);
			}
			return left;
		}

		private ExprNode ParseAdditive()
		{
			ExprNode left = ParseMultiplicative();
			while (Current.Kind == TokenKind.Operator && (Current.Text == "+" || Current.Text == "-"))
			{
				string op = Current.Text;
				Next();
				ExprNode right = ParseMultiplicative();
				left = new BinaryNode(op, left, right);
			}
			return left;
		}

		private ExprNode ParseMultiplicative()
		{
			ExprNode left = ParseUnary();
			while (true)
			{
				if (Current.Kind == TokenKind.Operator && (Current.Text == "*" || Current.Text == "/"))
				{
					string op = Current.Text;
					Next();
					ExprNode right = ParseUnary();
					left = new BinaryNode(op, left, right);
					continue;
				}
				if (StartsPrimary(Current))
				{
					// Implicit multiplication: 2x, 2(x+1), (x+1)(x-1), x y.
					ExprNode right = ParsePower();
					left = new BinaryNode("*", left, right);
					continue;
				}
				break;
			}
			return left;
		}

		private static bool StartsPrimary(Token token)
		{
			return token.Kind == TokenKind.Number || token.Kind == TokenKind.Identifier || token.Kind == TokenKind.LParen;
		}

		private ExprNode ParseUnary()
		{
			if (Current.Kind == TokenKind.Operator && Current.Text == "-")
			{
				Next();
				return new UnaryNode("@NEG", ParseUnary());
			}
			if (Current.Kind == TokenKind.Operator && Current.Text == "+")
			{
				Next();
				return ParseUnary();
			}
			if (Current.IsKeyword("not"))
			{
				Next();
				return new UnaryNode("@NOT", ParseUnary());
			}
			return ParsePower();
		}

		private ExprNode ParsePower()
		{
			ExprNode left = ParsePostfix();
			if (Current.Kind == TokenKind.Operator && (Current.Text == "^" || Current.Text == "**"))
			{
				Next();
				ExprNode right = ParseUnary();
				return new BinaryNode("^", left, right);
			}
			return left;
		}

		private ExprNode ParsePostfix()
		{
			ExprNode node = ParsePrimary();
			while (Current.Kind == TokenKind.Operator && (Current.Text == "!" || Current.Text == "%"))
			{
				string op = Current.Text == "!" ? "!" : "%";
				Next();
				node = new UnaryNode(op, node);
			}
			return node;
		}

		private ExprNode ParsePrimary()
		{
			Token token = Current;
			if (token.Kind == TokenKind.Number)
			{
				Next();
				return new NumberNode(token.Number);
			}
			if (token.Kind == TokenKind.LParen)
			{
				Next();
				ExprNode inner = ParseExpression();
				Expect(TokenKind.RParen, "')'");
				return new GroupNode(inner);
			}
			if (token.Kind == TokenKind.Identifier)
			{
				Next();
				string name = token.Text;
				if (string.Equals(name, "pi", StringComparison.Ordinal))
				{
					name = "\u03C0";
				}
				if (Current.Kind == TokenKind.LParen)
				{
					Next();
					List<ExprNode> args = new List<ExprNode>();
					if (Current.Kind != TokenKind.RParen)
					{
						args.Add(ParseExpression());
						while (Current.Kind == TokenKind.Comma)
						{
							Next();
							args.Add(ParseExpression());
						}
					}
					Expect(TokenKind.RParen, "')'");
					return new CallNode(name, args);
				}
				return new IdentifierNode(name);
			}
			throw new McpToolException("unexpected token '" + token.Text + "' in '" + _source + "'");
		}
	}

	// ------------------------------------------------------------------ AST -> S-expression

	private abstract class ExprNode
	{
		public abstract string ToSExpr(bool unitLabels);
	}

	private sealed class NumberNode : ExprNode
	{
		private readonly double _value;

		private readonly string _text;

		public NumberNode(double value)
		{
			_value = value;
			_text = FormatNumber(value);
		}

		public override string ToSExpr(bool unitLabels)
		{
			return _text;
		}
	}

	private sealed class IdentifierNode : ExprNode
	{
		private readonly string _name;

		public IdentifierNode(string name)
		{
			_name = name;
		}

		public override string ToSExpr(bool unitLabels)
		{
			return IdentifierAtom(_name, unitLabels);
		}
	}

	private sealed class BinaryNode : ExprNode
	{
		public string Op => _op;

		private readonly string _op;

		private readonly ExprNode _left;

		private readonly ExprNode _right;

		public BinaryNode(string op, ExprNode left, ExprNode right)
		{
			_op = op;
			_left = left;
			_right = right;
		}

		public override string ToSExpr(bool unitLabels)
		{
			return "(" + _op + " " + _left.ToSExpr(unitLabels) + " " + _right.ToSExpr(unitLabels) + ")";
		}
	}

	private sealed class UnaryNode : ExprNode
	{
		private readonly string _op;

		private readonly ExprNode _operand;

		public UnaryNode(string op, ExprNode operand)
		{
			_op = op;
			_operand = operand;
		}

		public override string ToSExpr(bool unitLabels)
		{
			return "(" + _op + " " + _operand.ToSExpr(unitLabels) + ")";
		}
	}

	private sealed class GroupNode : ExprNode
	{
		public ExprNode Inner => _inner;

		private readonly ExprNode _inner;

		public GroupNode(ExprNode inner)
		{
			_inner = inner;
		}

		public override string ToSExpr(bool unitLabels)
		{
			return "(@PARENS " + _inner.ToSExpr(unitLabels) + ")";
		}
	}

	private sealed class CallNode : ExprNode
	{
		private readonly string _name;

		private readonly List<ExprNode> _args;

		public CallNode(string name, List<ExprNode> args)
		{
			_name = name;
			_args = args;
		}

		public override string ToSExpr(bool unitLabels)
		{
			if (_name == "sqrt")
			{
				if (_args.Count != 1)
				{
					throw new McpToolException("sqrt expects 1 argument");
				}
				return "(@NTHROOT @PLACEHOLDER " + _args[0].ToSExpr(unitLabels) + ")";
			}
			if (_name == "abs")
			{
				if (_args.Count != 1)
				{
					throw new McpToolException("abs expects 1 argument");
				}
				return "(@ABS " + _args[0].ToSExpr(unitLabels) + ")";
			}
			StringBuilder args = new StringBuilder();
			for (int i = 0; i < _args.Count; i++)
			{
				if (i > 0)
				{
					args.Append(' ');
				}
				args.Append(_args[i].ToSExpr(unitLabels));
			}
			string argList;
			if (_args.Count == 0)
			{
				argList = "(@ARGS @PLACEHOLDER)";
			}
			else if (_args.Count == 1)
			{
				argList = "(@ARGS " + args + ")";
			}
			else
			{
				string sep = _args[0].ToSExpr(unitLabels);
				for (int i = 1; i < _args.Count; i++)
				{
					sep = "(@SEP " + sep + " " + _args[i].ToSExpr(unitLabels) + ")";
				}
				argList = "(@ARGS " + sep + ")";
			}
			return "(@APPLY " + IdentifierAtom(_name, unitLabels: false) + " " + argList + ")";
		}
	}

	private static string BuildArguments(IList<string> args)
	{
		if (args.Count == 0)
		{
			return "@PLACEHOLDER";
		}
		if (args.Count == 1)
		{
			return IdentifierAtom(args[0], unitLabels: false);
		}
		string sep = IdentifierAtom(args[0], unitLabels: false);
		for (int i = 1; i < args.Count; i++)
		{
			sep = "(@SEP " + sep + " " + IdentifierAtom(args[i], unitLabels: false) + ")";
		}
		return sep;
	}

	private static string IdentifierAtom(string name, bool unitLabels)
	{
		if (unitLabels)
		{
			return "(@LABEL UNIT " + name + ")";
		}
		return name;
	}

	// ------------------------------------------------------------------ S-expression -> readable text

	public static string RenderSExpr(string sexpr)
	{
		if (string.IsNullOrWhiteSpace(sexpr))
		{
			return "";
		}
		try
		{
			int index = 0;
			SNode node = ParseSNode(sexpr, ref index);
			if (node == null)
			{
				return sexpr;
			}
			return Render(node, 0);
		}
		catch (Exception)
		{
			return sexpr;
		}
	}

	private sealed class SNode
	{
		public string Atom;

		public bool IsString;

		public List<SNode> List;

		public bool IsList => List != null;
	}

	private static SNode ParseSNode(string text, ref int index)
	{
		while (index < text.Length && char.IsWhiteSpace(text[index]))
		{
			index++;
		}
		if (index >= text.Length)
		{
			return null;
		}
		if (text[index] == '(')
		{
			index++;
			SNode list = new SNode { List = new List<SNode>() };
			while (true)
			{
				while (index < text.Length && char.IsWhiteSpace(text[index]))
				{
					index++;
				}
				if (index >= text.Length)
				{
					return null;
				}
				if (text[index] == ')')
				{
					index++;
					return list;
				}
				SNode item = ParseSNode(text, ref index);
				if (item == null)
				{
					return null;
				}
				list.List.Add(item);
			}
		}
		string atom;
		bool isString = false;
		if (text[index] == '"')
		{
			isString = true;
			index++;
			StringBuilder sb = new StringBuilder();
			while (index < text.Length && text[index] != '"')
			{
				if (text[index] == '\\' && index + 1 < text.Length)
				{
					index++;
				}
				sb.Append(text[index]);
				index++;
			}
			if (index < text.Length)
			{
				index++;
			}
			atom = sb.ToString();
		}
		else
		{
			int start = index;
			while (index < text.Length && !char.IsWhiteSpace(text[index]) && text[index] != '(' && text[index] != ')')
			{
				index++;
			}
			atom = text.Substring(start, index - start);
		}
		return new SNode { Atom = atom, IsString = isString };
	}

	private static int Precedence(string op)
	{
		return op switch
		{
			"@OR" => 1,
			"@XOR" => 2,
			"@AND" => 3,
			"@EQ" or "@NEQ" or "<" or ">" or "@LEQ" or "@GEQ" => 4,
			"+" or "-" => 5,
			"*" or "/" => 6,
			"^" => 7,
			_ => 0
		};
	}

	private static string Render(SNode node, int minPrec)
	{
		if (node == null)
		{
			return "";
		}
		if (!node.IsList)
		{
			if (node.IsString)
			{
				return "\"" + node.Atom + "\"";
			}
			if (node.Atom == "@PLACEHOLDER" || node.Atom == "@RESULT" || node.Atom == "@RPLACEHOLDER")
			{
				return "";
			}
			return node.Atom ?? "";
		}
		if (node.List.Count == 0)
		{
			return "";
		}
		SNode head = node.List[0];
		string op = head.IsList ? "" : (head.Atom ?? "");
		List<SNode> kids = node.List.GetRange(1, node.List.Count - 1);
		switch (op)
		{
		case ":=":
		case "@GLOBAL_DEF":
		case "@ASSIGN":
			return Render(kids, 0, ":=");
		case "=":
			return kids.Count > 0 ? Render(kids[0], 0) : "";
		case "@EQ":
		case "@NEQ":
		case "<":
		case ">":
		case "@LEQ":
		case "@GEQ":
		case "@AND":
		case "@OR":
		case "@XOR":
		case "+":
		case "-":
		case "*":
		case "/":
		case "^":
		{
			if (kids.Count == 0)
			{
				return "";
			}
			if (kids.Count == 1)
			{
				return Render(kids[0], Precedence(op));
			}
			string symbol = op switch
			{
				"@EQ" => "=",
				"@NEQ" => "!=",
				"@LEQ" => "<=",
				"@GEQ" => ">=",
				"@AND" => " and ",
				"@OR" => " or ",
				"@XOR" => " xor ",
				_ => " " + op + " "
			};
			int prec = Precedence(op);
			string left = Render(kids[0], prec);
			string right = Render(kids[1], prec + (op == "^" ? 0 : 1));
			string text = left + symbol + right;
			return prec < minPrec ? "(" + text + ")" : text;
		}
		case "@NEG":
			return "-" + Render(kids.Count > 0 ? kids[0] : null, 8);
		case "@NOT":
			return "not " + Render(kids.Count > 0 ? kids[0] : null, 8);
		case "@PARENS":
			return "(" + Render(kids.Count > 0 ? kids[0] : null, 0) + ")";
		case "@ABS":
			return "abs(" + Render(kids.Count > 0 ? kids[0] : null, 0) + ")";
		case "@NTHROOT":
			if (kids.Count >= 2)
			{
				string root = Render(kids[0], 0);
				return (root.Length == 0 ? "sqrt(" : "root(" + root + ", ") + Render(kids[1], 0) + ")";
			}
			return "sqrt(" + Render(kids.Count > 0 ? kids[0] : null, 0) + ")";
		case "@FUNCTION":
			if (kids.Count >= 1)
			{
				string name = Render(kids[0], 0);
				string args = kids.Count > 1 ? RenderArgList(kids[1]) : "";
				return name + "(" + args + ")";
			}
			return "";
		case "@APPLY":
			if (kids.Count >= 1)
			{
				string fn = Render(kids[0], 0);
				string args = kids.Count > 1 ? RenderArgList(kids[1]) : "";
				if (fn == "\u221A")
				{
					return "sqrt(" + args + ")";
				}
				return fn + "(" + args + ")";
			}
			return "";
		case "@ARGS":
			return kids.Count > 0 ? RenderArgList(kids[0]) : "";
		case "@SEP":
			return Render(kids, 0, ", ");
		case "@LABEL":
			return kids.Count > 1 ? Render(kids[1], 0) : "";
		case "@RSCALE":
			return kids.Count > 0 ? Render(kids[0], 0) : "";
		case "@DET":
			return kids.Count > 0 ? "|" + Render(kids[0], 0) + "|" : "";
		case "@MATRIX":
		{
			if (kids.Count < 2)
			{
				return Render(kids, 0, " ");
			}
			int.TryParse(Render(kids[0], 0).Trim(), out int matrixRows);
			int.TryParse(Render(kids[1], 0).Trim(), out int matrixCols);
			if (matrixRows <= 0 || matrixCols <= 0 || kids.Count < 2 + matrixRows * matrixCols)
			{
				return Render(kids, 0, " ");
			}
			List<string> rowTexts = new List<string>();
			for (int r = 0; r < matrixRows; r++)
			{
				List<string> cells = new List<string>();
				for (int c = 0; c < matrixCols; c++)
				{
					cells.Add(Render(kids[2 + r * matrixCols + c], 0));
				}
				rowTexts.Add(string.Join("  ", cells));
			}
			return "[" + string.Join("; ", rowTexts) + "]";
		}
		case "@RANGE":
			return kids.Count >= 2 ? Render(kids[0], 0) + " .. " + Render(kids[1], 0) : "";
		case "@STEPRANGE":
			return kids.Count >= 3 ? Render(kids[0], 0) + ", " + Render(kids[1], 0) + " .. " + Render(kids[2], 0) : "";
		case "@DERIV":
		case "@PART_DERIV":
		{
			if (kids.Count < 3)
			{
				return "";
			}
			string dvar = Render(kids[0], 0).Trim();
			string degree = Render(kids[1], 0).Trim();
			string dbody = Render(kids[2], 0);
			string mark = op == "@DERIV" ? "d" : "\u2202";
			string exponent = degree.Length > 0 ? "^" + degree : "";
			return mark + exponent + "/" + mark + dvar + exponent + " (" + dbody + ")";
		}
		case "@INTEGRAL":
		{
			if (kids.Count < 4)
			{
				return Render(kids, 0, " ");
			}
			string lo = Render(kids[0], 0).Trim();
			string hi = Render(kids[1], 0).Trim();
			string ibody = Render(kids[2], 0);
			string ivar = Render(kids[3], 0).Trim();
			string bounds = (lo.Length == 0 && hi.Length == 0) ? "" : "(" + lo + ".." + hi + ") ";
			return "\u222B " + bounds + ibody + " d" + ivar;
		}
		case "@SUM":
		case "@PRODUCT":
		{
			if (kids.Count < 3)
			{
				return Render(kids, 0, " ");
			}
			string isText = Render(kids[0], 0).Trim();
			string upper = Render(kids[1], 0).Trim();
			string sbody = Render(kids[2], 0);
			string symbol = op == "@SUM" ? "\u2211" : "\u220F";
			return symbol + "(" + isText + ".." + upper + ") " + sbody;
		}
		case "@IS":
			return kids.Count >= 2 ? Render(kids[0], 0) + " = " + Render(kids[1], 0) : Render(kids, 0, " ");
		case "@LIMIT":
		{
			if (kids.Count < 4)
			{
				return Render(kids, 0, " ");
			}
			string lvar = Render(kids[0], 0).Trim();
			string approach = Render(kids[1], 0).Trim();
			string side = kids[2].IsList ? "" : (kids[2].Atom ?? "");
			string marker = side == "@LEFT_HAND" ? "-" : side == "@RIGHT_HAND" ? "+" : "";
			string lbody = Render(kids[3], 0);
			return "lim(" + lvar + "->" + approach + marker + ") " + lbody;
		}
		case "@SYM_EVAL":
		{
			if (kids.Count == 0)
			{
				return "";
			}
			string symBody = Render(kids[0], 0);
			string keywords = kids.Count > 1 ? Render(kids[1], 0).Trim() : "";
			string symResult = "";
			if (kids.Count > 2)
			{
				SNode resultKid = kids[2];
				bool placeholder = (!resultKid.IsList && (resultKid.Atom == "@RESULT" || resultKid.Atom == "@PLACEHOLDER")) ||
					(resultKid.IsList && resultKid.List.Count > 0 && !resultKid.List[0].IsList &&
					 (resultKid.List[0].Atom == "@RESULT" || resultKid.List[0].Atom == "@PLACEHOLDER"));
				if (!placeholder)
				{
					symResult = Render(resultKid, 0);
				}
			}
			string symHead = symBody + (keywords.Length > 0 ? " " + keywords : "");
			return symResult.Length > 0 ? symHead + " -> " + symResult : symHead + " -> ?";
		}
		case "@KW_STACK":
			return Render(kids, 0, " ").Trim();
		case "@PROGRAM":
		case "@BODY":
			return Render(kids, 0, "; ");
		case "@FOR":
			return kids.Count >= 3
				? "for " + Render(kids[0], 0) + " in " + Render(kids[1], 0) + " " + Render(kids[2], 0)
				: Render(kids, 0, " ");
		case "@WHILE":
			return kids.Count >= 2 ? "while " + Render(kids[0], 0) + " " + Render(kids[1], 0) : Render(kids, 0, " ");
		case "@IF":
		{
			List<string> parts = new List<string>();
			int i = 0;
			while (i + 1 < kids.Count)
			{
				parts.Add("if " + Render(kids[i], 0) + " then " + Render(kids[i + 1], 0));
				i += 2;
			}
			if (i < kids.Count)
			{
				parts.Add("else " + Render(kids[i], 0));
			}
			return string.Join(" ", parts);
		}
		case "@BREAK":
			return "break";
		case "@CONTINUE":
			return "continue";
		case "@RETURN":
			return kids.Count > 0 ? "return " + Render(kids[0], 0) : "return";
		case "!":
		case "%":
			return Render(kids.Count > 0 ? kids[0] : null, 8) + op;
		default:
			return Render(kids, 0, " ");
		}
	}

	private static string RenderArgList(SNode node)
	{
		if (node == null)
		{
			return "";
		}
		if (node.IsList)
		{
			string head = node.List.Count > 0 && !node.List[0].IsList ? (node.List[0].Atom ?? "") : "";
			if (head == "@SEP")
			{
				return Render(node, 0);
			}
			if (head == "@ARGS")
			{
				return node.List.Count > 1 ? RenderArgList(node.List[1]) : "";
			}
		}
		return Render(node, 0);
	}

	private static string Render(List<SNode> kids, int minPrec, string separator)
	{
		List<string> parts = new List<string>();
		foreach (SNode kid in kids)
		{
			parts.Add(Render(kid, minPrec));
		}
		return string.Join(separator, parts);
	}
}
