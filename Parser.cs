
using System;



public class Parser {
	public const int _EOF = 0;
	public const int _ident = 1;
	public const int _number = 2;
	public const int _string = 3;
	public const int _ANALIZAR = 4;
	public const int _DATOS = 5;
	public const int _FILTRAR = 6;
	public const int _WHERE = 7;
	public const int _AGRUPAR = 8;
	public const int _POR = 9;
	public const int _CALCULAR = 10;
	public const int _GRAFICAR = 11;
	public const int _GUARDAR = 12;
	public const int _COMO = 13;
	public const int _PROMEDIO = 14;
	public const int _SUMA = 15;
	public const int _COUNT = 16;
	public const int _BARRAS = 17;
	public const int _LINEA = 18;
	public const int _DISPERSION = 19;
	public const int maxT = 32;

	const bool _T = true;
	const bool _x = false;
	const int minErrDist = 2;
	
	public Scanner scanner;
	public Errors  errors;

	public Token t;    // last recognized token
	public Token la;   // lookahead token
	int errDist = minErrDist;



	public Parser(Scanner scanner) {
		this.scanner = scanner;
		errors = new Errors();
	}

	void SynErr (int n) {
		if (errDist >= minErrDist) errors.SynErr(la.line, la.col, n);
		errDist = 0;
	}

	public void SemErr (string msg) {
		if (errDist >= minErrDist) errors.SemErr(t.line, t.col, msg);
		errDist = 0;
	}
	
	void Get () {
		for (;;) {
			t = la;
			la = scanner.Scan();
			if (la.kind <= maxT) { ++errDist; break; }

			la = t;
		}
	}
	
	void Expect (int n) {
		if (la.kind==n) Get(); else { SynErr(n); }
	}
	
	bool StartOf (int s) {
		return set[s, la.kind];
	}
	
	void ExpectWeak (int n, int follow) {
		if (la.kind == n) Get();
		else {
			SynErr(n);
			while (!StartOf(follow)) Get();
		}
	}


	bool WeakSeparator(int n, int syFol, int repFol) {
		int kind = la.kind;
		if (kind == n) {Get(); return true;}
		else if (StartOf(repFol)) {return false;}
		else {
			SynErr(n);
			while (!(set[syFol, kind] || set[repFol, kind] || set[0, kind])) {
				Get();
				kind = la.kind;
			}
			return StartOf(syFol);
		}
	}

	
	void LenguajeAnalisisDatos() {
		while (StartOf(1)) {
			Comando();
		}
	}

	void Comando() {
		switch (la.kind) {
		case 4: {
			AnalizarDatos();
			break;
		}
		case 6: {
			FiltrarDatos();
			break;
		}
		case 8: {
			AgruparDatos();
			break;
		}
		case 10: {
			CalcularDatos();
			break;
		}
		case 11: {
			GraficarDatos();
			break;
		}
		case 12: {
			GuardarResultado();
			break;
		}
		default: SynErr(33); break;
		}
	}

	void AnalizarDatos() {
		Expect(4);
		Expect(5);
		Expect(3);
	}

	void FiltrarDatos() {
		Expect(6);
		Expect(7);
		Expression();
	}

	void AgruparDatos() {
		Expect(8);
		Expect(9);
		Expect(1);
	}

	void CalcularDatos() {
		Expect(10);
		Funcion();
		while (la.kind == 20) {
			Get();
			Funcion();
		}
	}

	void GraficarDatos() {
		Expect(11);
		Expect(23);
		Expect(24);
		if (la.kind == 17) {
			Get();
		} else if (la.kind == 18) {
			Get();
		} else if (la.kind == 19) {
			Get();
		} else SynErr(34);
		if (la.kind == 25) {
			Get();
			Expect(24);
			Expect(1);
		}
		if (la.kind == 26) {
			Get();
			Expect(24);
			Expect(1);
		}
	}

	void GuardarResultado() {
		Expect(12);
		Expect(13);
		Expect(3);
	}

	void Expression() {
		if (la.kind == 1) {
			Get();
			Expect(27);
			Expect(2);
		} else if (la.kind == 1) {
			Get();
			Expect(28);
			Expect(2);
		} else if (la.kind == 1) {
			Get();
			Expect(29);
			Expect(2);
		} else if (la.kind == 1) {
			Get();
			Expect(30);
			Expect(2);
		} else if (la.kind == 1) {
			Get();
			Expect(31);
			if (la.kind == 2) {
				Get();
			} else if (la.kind == 3) {
				Get();
			} else SynErr(35);
		} else SynErr(36);
	}

	void Funcion() {
		if (la.kind == 14) {
			Get();
		} else if (la.kind == 15) {
			Get();
		} else if (la.kind == 16) {
			Get();
		} else SynErr(37);
		Expect(21);
		Expect(1);
		Expect(22);
	}



	public void Parse() {
		la = new Token();
		la.val = "";		
		Get();
		LenguajeAnalisisDatos();
		Expect(0);

	}
	
	static readonly bool[,] set = {
		{_T,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x},
		{_x,_x,_x,_x, _T,_x,_T,_x, _T,_x,_T,_T, _T,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x,_x,_x, _x,_x}

	};
} // end Parser


public class Errors {
	public int count = 0;                                    // number of errors detected
	public System.IO.TextWriter errorStream = Console.Out;   // error messages go to this stream
	public string errMsgFormat = "-- line {0} col {1}: {2}"; // 0=line, 1=column, 2=text

	public virtual void SynErr (int line, int col, int n) {
		string s;
		switch (n) {
			case 0: s = "EOF expected"; break;
			case 1: s = "ident expected"; break;
			case 2: s = "number expected"; break;
			case 3: s = "string expected"; break;
			case 4: s = "ANALIZAR expected"; break;
			case 5: s = "DATOS expected"; break;
			case 6: s = "FILTRAR expected"; break;
			case 7: s = "WHERE expected"; break;
			case 8: s = "AGRUPAR expected"; break;
			case 9: s = "POR expected"; break;
			case 10: s = "CALCULAR expected"; break;
			case 11: s = "GRAFICAR expected"; break;
			case 12: s = "GUARDAR expected"; break;
			case 13: s = "COMO expected"; break;
			case 14: s = "PROMEDIO expected"; break;
			case 15: s = "SUMA expected"; break;
			case 16: s = "COUNT expected"; break;
			case 17: s = "BARRAS expected"; break;
			case 18: s = "LINEA expected"; break;
			case 19: s = "DISPERSION expected"; break;
			case 20: s = "\",\" expected"; break;
			case 21: s = "\"(\" expected"; break;
			case 22: s = "\")\" expected"; break;
			case 23: s = "\"tipo\" expected"; break;
			case 24: s = "\"=\" expected"; break;
			case 25: s = "\"eje_x\" expected"; break;
			case 26: s = "\"eje_y\" expected"; break;
			case 27: s = "\">\" expected"; break;
			case 28: s = "\"<\" expected"; break;
			case 29: s = "\">=\" expected"; break;
			case 30: s = "\"<=\" expected"; break;
			case 31: s = "\"==\" expected"; break;
			case 32: s = "??? expected"; break;
			case 33: s = "invalid Comando"; break;
			case 34: s = "invalid GraficarDatos"; break;
			case 35: s = "invalid Expression"; break;
			case 36: s = "invalid Expression"; break;
			case 37: s = "invalid Funcion"; break;

			default: s = "error " + n; break;
		}
		errorStream.WriteLine(errMsgFormat, line, col, s);
		count++;
	}

	public virtual void SemErr (int line, int col, string s) {
		errorStream.WriteLine(errMsgFormat, line, col, s);
		count++;
	}
	
	public virtual void SemErr (string s) {
		errorStream.WriteLine(s);
		count++;
	}
	
	public virtual void Warning (int line, int col, string s) {
		errorStream.WriteLine(errMsgFormat, line, col, s);
	}
	
	public virtual void Warning(string s) {
		errorStream.WriteLine(s);
	}
} // Errors


public class FatalError: Exception {
	public FatalError(string m): base(m) {}
}
