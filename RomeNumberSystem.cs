class RomeNumberSystem {
	private readonly char[] _numerals = {'0', 'I', 'V', 'X', 'L', 'C', 'D', 'M'};
	private readonly int[] _values = {0, 1, 5, 10, 50, 100, 500, 1000};
	
	public int? FromRome(string num) {
		if(string.IsNullOrEmpty(num)) {
			return null;
		}

		int sign = 1;
		if(num[0] == '-') {
			num = num.Substring(1);
			sign = -1;
		}
		
		num = num.ToUpper();
		var n = num.Length;
		
		var numCodes = new int[n];
		for(int i = 0; i < n; i++) {
			numCodes[i] = Array.IndexOf(_numerals, num[i]);
			if(numCodes[i] == -1) {
				return null;
			}
		}
		
		int prev = numCodes[0];
		int reps = 1, res = 0;
		for(int i = 1; i < n; i++) {
			if(numCodes[i] == prev) {
				reps++;
			} else {
				var val = _values[prev];
				if(val < _values[numCodes[i]]) {
					res -= val * reps;
				} else {
					res += val * reps;
				}

				reps = 1;
				prev = numCodes[i];
			}
		}
		res += _values[prev] * reps;
		
		return res * sign;
	}

	public string ToRome(int num) {
		string res = "";
		if(num < 0) {
			res += '-';
			num = Math.Abs(num);
		}
		if(num == 0) {
			res += '0';
		}
		for(int i = _numerals.Length - 1; i > 0; i--) {
			var val = _values[i];
			while(num - val >= 0) {
				num -= val;
				res += _numerals[i];
			}
		}
		return res;
	}

	public string? Sum(string a, string b) {
		int? aNum = FromRome(a), bNum = FromRome(b);
		if(aNum == null || bNum == null) {
			return null;
		}

		return ToRome(aNum.Value + bNum.Value);
	}

	public string? Subtract(string a, string b) {
		int? aNum = FromRome(a), bNum = FromRome(b);
		if(aNum == null || bNum == null) {
			return null;
		}

		return ToRome(aNum.Value - bNum.Value);
	}
	
	public string? Multiply(string a, string b) {
		int? aNum = FromRome(a), bNum = FromRome(b);
		if(aNum == null || bNum == null) {
			return null;
		}

		return ToRome(aNum.Value * bNum.Value);
	}

	public int? Digit(string num, int n) {
		int? numInt = FromRome(num);
		if(numInt == null) {
			return null;
		}
		int absNum = Math.Abs(numInt.Value);
		int divNum = absNum;
		int len = 0;
		while(divNum > 0) {
			len++;
			divNum /= 10;
		}
		if(n < 1 || n > len) {
			return null;
		}
		divNum = absNum;
		for(int i = 0; i < len - n; i++) {
			divNum /= 10;
		}
		return divNum % 10;
	}
}
