class RomanNumber {
	static readonly Dictionary<char, int> _romans = new Dictionary<char, int>() {
		['0'] = 0, ['I'] = 1, ['V'] = 5, ['X'] = 10, ['L'] = 50, ['C'] = 100, ['D'] = 500, ['M'] = 1000
	};
	public int Value;
	public string RomanValue {
		get => ToString();
	}

	public RomanNumber(int value) {
		this.Value = value;
	}
	public RomanNumber(string value) {
		this.Value = RomanToInt(value);
	}
	public RomanNumber() {
		this.Value = 0;
	}

	public static int RomanToInt(string num) {
		int sign = 1;
		if(num[0] == '-') {
			num = num.Substring(1);
			sign = -1;
		}
		num = num.ToUpper();
		var n = num.Length;
		
		char prev = num[0];
		int reps = 1, res = 0;
		for(int i = 1; i < n; i++) {
			if(num[i] == prev) {
				reps++;
			} else {
				var val = _romans[prev];
				if(val < _romans[num[i]])
					res -= val * reps;
				else
					res += val * reps;
				reps = 1;
				prev = num[i];
			}
		}
		res += _romans[prev] * reps;

		return res * sign;
	}

	public static string IntToRoman(int num) {
		string res = "";
		if(num < 0) {
			res += '-';
			num = Math.Abs(num);
		}
		if(num == 0)
			res += '0';
		var sorted = _romans.OrderByDescending(kvp => kvp.Value);
		foreach(var kvp in sorted) {
			var val = kvp.Value;
			if(val == 0) {
				continue;
			}
			while(num - val >= 0) {
				num -= val;
				res += kvp.Key;
			}
		}
		return res;
	}

	public static RomanNumber operator+(RomanNumber a, RomanNumber b) => new RomanNumber(a.Value + b.Value);
	public static RomanNumber operator-(RomanNumber a, RomanNumber b) => new RomanNumber(a.Value - b.Value);
	public static RomanNumber operator*(RomanNumber a, RomanNumber b) => new RomanNumber(a.Value * b.Value);
	public static RomanNumber operator/(RomanNumber a, RomanNumber b) => new RomanNumber(a.Value / b.Value);
	
	public static bool operator==(RomanNumber a, RomanNumber b) => a.Value == b.Value;
	public static bool operator!=(RomanNumber a, RomanNumber b) => !(a.Value == b.Value);
	public static bool operator>(RomanNumber a, RomanNumber b) => a.Value > b.Value;
	public static bool operator<(RomanNumber a, RomanNumber b) => a.Value < b.Value;
	public static bool operator>=(RomanNumber a, RomanNumber b) => a.Value >= b.Value;
	public static bool operator<=(RomanNumber a, RomanNumber b) => a.Value <= b.Value;

	public override bool Equals(object? obj) {
		if(obj is RomanNumber r) {
			return Value == r.Value;
		}
		if(obj is int n) {
			return Value == n;
		}
		return false;
	}

	public override int GetHashCode() => Value;
	
	public override string ToString() => IntToRoman(Value);
}
