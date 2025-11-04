using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace practica1._1
{
    public partial class Form1 : Form
    {
        Dictionary<string, string> PalabrasReservadas = new Dictionary<string, string>()
        {
            //diccionario con palabras reservadas y sus traducciones
            {"abstract","abstracto"},
            {"as","como"},
            {"base","base"},
            {"bool","booleano"},
            {"break","romper"},
            {"byte","byte"},
            {"case","caso"},
            {"catch","capturar"},
            {"char","caracter"},
            {"checked","verificado"},
            {"class","clase"},
            {"const","constante"},
            {"continue","continuar"},
            {"decimal","decimal"},
            {"default","predeterminado"},
            {"delegate","delegado"},
            {"do","hacer"},
            {"double","doble"},
            {"else","sino"},
            {"enum","enumeracion"},
            {"event","evento"},
            {"explicit","explicito"},
            {"extern","externo"},
            {"false","falso"},
            {"finally","finalmente"},
            {"fixed","fijo"},
            {"float","flotante"},
            {"for","para"},
            {"foreach","paraCada"},
            {"goto","irA"},
            {"main", "principal" },
            {"if","si"},
            {"implicit","implicito"},
            {"in","en"},
            {"include", "incluir"},
            {"int","entero"},
            {"interface","interfaz"},
            {"internal","interno"},
            {"is","es"},
            {"lock","bloquear"},
            {"long","largo"},
            {"namespace","espacioNombres"},
            {"new","nuevo"},
            {"null","nulo"},
            {"object","objeto"},
            {"operator","operador"},
            {"out","fuera"},
            {"override","sobrescribir"},
            {"params","parametros"},
            {"private","privado"},
            {"protected","protegido"},
            {"public","publico"},
            {"readonly","soloLectura"},
            {"ref","referencia"},
            {"return","retornar"},
            {"sbyte","sbyte"},
            {"sealed","sellado"},
            {"short","corto"},
            {"sizeof","tamano"},
            {"stackalloc","stackalloc"},
            {"static","estatico"},
            {"string","cadena"},
            {"struct","estructura"},
            {"switch","switch"},
            {"this","este"},
            {"throw","lanzar"},
            {"true","verdadero"},
            {"try","intentar"},
            {"typeof","tipoDe"},
            {"uint","uint"},
            {"ulong","ulong"},
            {"unchecked","noVerificado"},
            {"unsafe","inseguro"},
            {"ushort","ushort"},
            {"using","usando"},
            {"virtual","virtual"},
            {"void","vacio"},
            {"volatile","volatil"},
            {"while","mientras"}
        };

        public Form1()
        {
            InitializeComponent();
            compilarsolucionToolStripMenuItem.Enabled = false;
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            archivo = null;

        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog VentanaGuardar = new SaveFileDialog();
            VentanaGuardar.Filter = "Texto|*.c";
            if (VentanaGuardar.ShowDialog() == DialogResult.OK)
            {
                archivo = VentanaGuardar.FileName;
                using (StreamWriter Escribir = new StreamWriter(archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
            }
            Form1.ActiveForm.Text = "Mi Compilador - " + archivo;

        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            guardar();

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog VentanaAbrir = new OpenFileDialog();
            VentanaAbrir.Filter = "Texto|*.c";
            if (VentanaAbrir.ShowDialog() == DialogResult.OK)
            {
                archivo = VentanaAbrir.FileName;
                using (StreamReader Leer = new StreamReader(archivo))
                {
                    richTextBox1.Text = Leer.ReadToEnd();
                }
            }
            Form1.ActiveForm.Text = "Mi Compilador - " + archivo;
            compilarsolucionToolStripMenuItem.Enabled = true;
        }

        private void compilarToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void guardar()
        {
            SaveFileDialog VentanaGuardar = new SaveFileDialog();
            VentanaGuardar.Filter = "Texto|*.c";
            if (archivo != null)
            {
                using (StreamWriter Escribir = new StreamWriter(archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
            }
            else
            {
                if (VentanaGuardar.ShowDialog() == DialogResult.OK)
                {
                    archivo = VentanaGuardar.FileName;
                    using (StreamWriter Escribir = new StreamWriter(archivo))
                    {
                        Escribir.Write(richTextBox1.Text);
                    }
                }
            }
            Form1.ActiveForm.Text = "Mi Compilador - " + archivo;
        }
        private char Tipo_caracter(int caracter)
        {
            if (caracter >= 65 && caracter <= 90 || caracter >= 97 && caracter <= 122) { return 'l'; }
            else
            {
                if (caracter >= 48 && caracter <= 57) { return 'd'; }
                else
                {
                    switch (caracter)
                    {
                        case 10: return 'n';
                        case 34: return '"';
                        case 39: return 'c';
                        case 32: return 'e';
                        default: return 's';
                    }
                }
            }
        }
        private void Simbolo()
        {
            if (i_caracter == 33 ||
                i_caracter >= 35 && i_caracter <= 38 ||
                i_caracter >= 40 && i_caracter <= 45 ||
                i_caracter == 47 ||
                i_caracter >= 58 && i_caracter <= 62 ||
                i_caracter == 91 ||
                i_caracter == 93 ||
                i_caracter == 94 ||
                i_caracter == 123 ||
                i_caracter == 124 ||
                i_caracter == 125
                ) { elemento = ((char)i_caracter).ToString(); }
            else { Error(i_caracter); }
        }
        private void Cadena()
        {
            do
            {
                i_caracter = Leer.Read();
                if (i_caracter == 10) Numero_linea++;
            } while (i_caracter != 34 && i_caracter != -1);
            if (i_caracter == -1) Error(-1);
        }
        private void Caracter()
        {
            i_caracter = Leer.Read();
            i_caracter = Leer.Read();
            if (i_caracter != 39) Error(39);
        }
        private void Error(int i_caracter)
        {
            richTextBox2.AppendText("Error léxico " + (char)i_caracter + ", línea " + Numero_linea + "\n");
            N_error++;
        }

        private void Archivo_Libreria()
        {
            i_caracter = Leer.Read();
            if ((char)i_caracter == 'h') { elemento = "Archivo Libreria"; i_caracter = Leer.Read(); }
            else { Error(i_caracter); }
        }
        private bool Palabra_Reservada()
        {
            if (P_Reservadas.IndexOf(elemento) >= 0) return true;
            return false;
        }
        private void Identificador()
        {
            string palabra = "";

            do
            {
                palabra += (char)i_caracter;
                i_caracter = Leer.Read();
            } while (Tipo_caracter(i_caracter) == 'l' || Tipo_caracter(i_caracter) == 'd');

            if ((char)i_caracter == '.')
            {
                Archivo_Libreria();
            }
            else
            {
                if (PalabrasReservadas.ContainsKey(palabra))
                    elemento = palabra;
                else
                    elemento = "identificador";
            }
        }
        private void Numero_Real()
        {
            do
            {
                i_caracter = Leer.Read();
            } while (Tipo_caracter(i_caracter) == 'd');
            elemento = "numero_real";
        }
        private void Numero()
        {
            string num = "";
            do
            {
                num += (char)i_caracter;
                i_caracter = Leer.Read();
            } while (Tipo_caracter(i_caracter) == 'd');

            if ((char)i_caracter == '.')
                Numero_Real();
            else
                elemento = "numero_entero";
        }
   

        private void analizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text != "")
            {
                Console.WriteLine(richTextBox2.Text = "Analisis del texto:" + richTextBox1.Text);
            }
            else
            {
                MessageBox.Show("No hay nada que analizar.");
            }
        }
        private int N_errorSintactico = 0;

        private void compilarsolucionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox2.Text = "";
            guardar();
            elemento = "";
            N_error = 0;
            Numero_linea = 1;
            archivoback = archivo.Remove(archivo.Length - 1) + "back";
            Escribir = new StreamWriter(archivoback);
            Leer = new StreamReader(archivo);
            i_caracter = Leer.Read();
            do
            {
                elemento = "";
                switch (Tipo_caracter(i_caracter))
                {

                    case 'l': Identificador(); Escribir.WriteLine(elemento); break;
                    case 'd': Numero(); Escribir.WriteLine(elemento); break;
                    case 's': Simbolo(); Escribir.WriteLine(elemento); i_caracter = Leer.Read(); break;
                    case '"': Cadena(); Escribir.WriteLine("cadena"); i_caracter = Leer.Read(); break;
                    case 'c': Caracter(); Escribir.WriteLine("caracter"); i_caracter = Leer.Read(); break;
                    case 'n': i_caracter = Leer.Read(); Numero_linea++; Escribir.WriteLine("LF"); break;
                    case 'e': i_caracter = Leer.Read(); break;
                    default: Error(i_caracter); break;
                }

            } while (i_caracter != -1);

            richTextBox2.AppendText("Errores: " + N_error);
            Escribir.Close();
            Leer.Close();


            string archivoTrad = archivo.Remove(archivo.Length - 1) + "trad";
            using (StreamWriter EscribirTrad = new StreamWriter(archivoTrad))
            {
                string codigoTraducido = TraducirCodigo(richTextBox1.Text);
                EscribirTrad.Write(codigoTraducido);
            }



        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            compilarsolucionToolStripMenuItem.Enabled = true;
        }

        private void traducirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(richTextBox1.Text))
            {
                richTextBox2.Text = TraducirCodigo(richTextBox1.Text);
            }
            else
            {
                MessageBox.Show("No hay texto para traducir.");
            }
        }

        private string TraducirCodigo(string codigo)
        {
            foreach (var palabra in PalabrasReservadas)
            {

                string patron = $@"\b{Regex.Escape(palabra.Key)}\b";
                codigo = Regex.Replace(codigo, patron, palabra.Value);
            }

            return codigo;
        }

        private bool Comentario(StreamReader Leer, ref int i_caracter, ref int Numero_linea)
        {

            if (i_caracter != '/')
                return false;

            i_caracter = Leer.Read();


            if (i_caracter == '/')
            {

                while (i_caracter != '\n' && i_caracter != -1)
                {
                    i_caracter = Leer.Read();
                }
                return true;
            }


            if (i_caracter == '*')
            {
                bool finComentario = false;

                while (!finComentario && i_caracter != -1)
                {
                    i_caracter = Leer.Read();

                    if (i_caracter == '\n')
                        Numero_linea++;

                    if (i_caracter == '*')
                    {
                        i_caracter = Leer.Read();
                        if (i_caracter == '/')
                        {
                            finComentario = true;
                            i_caracter = Leer.Read();
                            break;
                        }
                    }
                }

                if (!finComentario)
                {
                    Error(i_caracter);
                }

                return true;
            }


            return false;
        }

        private void Archivo_sintactico()
        {
            Numero_linea = 1;
            N_error = 0;
            N_errorSintactico = 0;
            token = "";

            try
            {
                using (StreamReader sr = new StreamReader(archivoback))
                {
                    while (!sr.EndOfStream)
                    {
                        token = sr.ReadLine();

                        if (string.IsNullOrWhiteSpace(token) || token == "LF")
                        {
                            Numero_linea++;
                            continue;
                        }

                        // Ejemplo: si no es palabra esperada, se incrementa error sintáctico
                        if (token != "int" && token != "float" && token != "char" &&
                            token != "identificador" && token != "numero_entero" &&
                            token != "numero_real" && token != "cadena" && token != "caracter")
                        {
                            N_errorSintactico++;
                        }

                        Numero_linea++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el archivo .back: " + ex.Message);
            }

            richTextBox2.Clear();
            richTextBox2.AppendText($"Errores léxicos: {N_error}\n");
            richTextBox2.AppendText($"Errores sintácticos: {N_errorSintactico}\n");
        }
        private void analisarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Archivo_sintactico();
        }
        private int Cabecera(StreamReader sr)
        {
            string token;
            int NumError = 0;

            token = sr.ReadLine();

            while (token != null)
            {
                if (string.IsNullOrWhiteSpace(token))
                {
                    token = sr.ReadLine();
                    continue;
                }

                switch (token.Trim())
                {
                    case "#":
                        if (Directiva_Proc(sr) == 0)
                            NumError++;
                        break;

                    default:

                        return NumError;
                }

                token = sr.ReadLine();
            }

            return NumError;
        }
        private int Directiva_Proc(StreamReader sr)
        {
            {
                string token = sr.ReadLine();
                if (token == null) return 0;

                token = token.Trim();


                switch (token)
                {
                    case "include":
                        token = sr.ReadLine()?.Trim();
                        if (token == "<")
                        {
                            token = sr.ReadLine()?.Trim();
                            if (token == "Archivo Libreria")
                            {
                                token = sr.ReadLine()?.Trim();
                                if (token == ">")
                                {
                                    return 1;
                                }
                                else
                                {
                                    richTextBox2.AppendText("Error sintáctico: se esperaba '>'\n");
                                    N_error++;
                                    return 0;
                                }
                            }
                            else
                            {
                                richTextBox2.AppendText("Error sintáctico: se esperaba un archivo de librería\n");
                                N_error++;
                                return 0;
                            }
                        }
                        else if (token == "cadena")
                        {
                            return 1;
                        }
                        else
                        {
                            richTextBox2.AppendText("Error sintáctico: se esperaba '<' o 'cadena'\n");
                            N_error++;
                            return 0;
                        }

                    default:
                        richTextBox2.AppendText("Error sintáctico: se esperaba una directiva válida (include)\n");
                        N_error++;
                        return 0;
                }
            }
        }
        private void analizarDirectivaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            {
                richTextBox2.Clear();
                Numero_linea = 1;
                N_error = 0;

                try
                {
                    using (StreamReader sr = new StreamReader(archivoback))
                    {
                        string token;
                        while ((token = sr.ReadLine()) != null)
                        {
                            if (string.IsNullOrWhiteSpace(token))
                            {
                                Numero_linea++;
                                continue;
                            }

                            // Si detecta una directiva (#)
                            if (token.Trim() == "#")
                            {
                                richTextBox2.AppendText("Detectada directiva de preprocesador en línea " + Numero_linea + "\n");

                                int resultado = Directiva_Proc(sr);
                                if (resultado == 1)
                                    richTextBox2.AppendText("Directiva válida\n");
                                else
                                    richTextBox2.AppendText("Error en la directiva de preprocesador\n");
                            }

                            Numero_linea++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al abrir el archivo .back: " + ex.Message);
                }

                richTextBox2.AppendText("\nErrores encontrados: " + N_error + "\n");
            }

        }
        private void Declaracion(StreamReader sr)
        {
            token = sr.ReadLine();
            if (token == null) return;

            if (token == "int" || token == "float" || token == "char")
            {
                token = sr.ReadLine();
                if (token == "identificador")
                {
                    Dec_VGlobal(sr);
                }
                else
                {
                    ErrorS(token, "identificador");
                }
            }
            else
            {
                ErrorS(token, "tipo de dato válido");
            }
        }

        private void Dec_VGlobal(StreamReader sr)
        {
            token = sr.ReadLine();
            switch (token)
            {
                case "=":
                    if (Constante(sr) == 1)
                    {
                        token = sr.ReadLine();
                        if (token != ";")
                        {
                            ErrorS(token, ";");
                        }
                    }
                    else
                    {
                        ErrorS(token, "valor constante válido");
                    }
                    break;

                case "[":
                    D_Arreglos(sr);
                    break;

                case ";":
                    // declaración simple sin inicialización
                    break;

                default:
                    ErrorS(token, "símbolo de fin de declaración ';'");
                    break;
            }
        }

        private int Constante(StreamReader sr)
        {
            token = sr.ReadLine();
            switch (token)
            {
                case "-":
                    token = sr.ReadLine();
                    if (token == "numero_real" || token == "numero_entero" || token == "identificador")
                        return 1;
                    else
                        return 0;

                case "numero_real":
                case "numero_entero":
                case "caracter":
                case "identificador":
                    return 1;

                default:
                    return 0;
            }
        }
        private string token;
        private void D_Arreglos(StreamReader sr)
        {
            while (token == "[")
            {
                token = sr.ReadLine();
                if (token == "numero_entero" || token == "identificador")
                {
                    token = sr.ReadLine();
                    if (token != "]")
                    {
                        ErrorS(token, "]");
                        return;
                    }
                    token = sr.ReadLine();
                }
                else
                {
                    ErrorS(token, "valor de dimensión");
                    return;
                }
            }

            switch (token)
            {
                case ";":
                    break;

                case "=":
                    token = sr.ReadLine();
                    if (token == "{")
                    {
                        Bloque_Inicializacion(sr);
                        if (token == "}")
                        {
                            token = sr.ReadLine();
                            if (token != ";")
                            {
                                ErrorS(token, ";");
                            }
                        }
                        else
                        {
                            ErrorS(token, "}");
                        }
                    }
                    else
                    {
                        ErrorS(token, "{");
                    }
                    break;

                default:
                    ErrorS(token, "declaración válida de arreglo");
                    break;
            }
        }

        private void Bloque_Inicializacion(StreamReader sr)
        {
            
            int nivel = 1;
            while ((token = sr.ReadLine()) != null)
            {
                if (token == "{") nivel++;
                else if (token == "}") nivel--;

                if (nivel == 0) break;
            }
        }

        private void ErrorS(string token, string esperado)
        {
            richTextBox2.AppendText($"Error sintáctico: se encontró '{token}', se esperaba '{esperado}' en línea {Numero_linea}\n");
            N_error++;
        }

        private void analizarDeclaracionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox2.Clear();
            N_error = 0;
            N_errorSintactico = 0;
            Numero_linea = 1;

            string archivoAnalizar = archivo.Remove(archivo.Length - 1) + "back";
            if (!File.Exists(archivoAnalizar))
            {
                MessageBox.Show("Debe compilar antes de analizar declaraciones.");
                return;
            }

            try
            {
                using (StreamReader sr = new StreamReader(archivoAnalizar))
                {
                    string token;
                    while ((token = sr.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(token)) continue;
                        if (token == "error") N_errorSintactico++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al analizar el archivo: " + ex.Message);
            }

            richTextBox2.AppendText($"Errores léxicos: {N_error}\n");
            richTextBox2.AppendText($"Errores sintácticos: {N_errorSintactico}\n");
        }
    }
}
