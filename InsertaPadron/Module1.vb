Imports System.IO
Imports System.Data.Odbc
Module Module1
    Public Function ultimo_dia_mes(mes As String)
        Dim enero, febrero, marzo, abril, mayo, junio, julio, agosto, septiembre, octubre, noviembre, diciembre As String


        enero = "31"
        febrero = "28"
        marzo = "31"
        abril = "30"
        mayo = "31"
        junio = "30"
        julio = "31"
        agosto = "31"
        septiembre = "30"
        octubre = "31"
        noviembre = "30"
        diciembre = "31"

        Select Case mes
            Case "01"
                Return enero
            Case "02"
                Return febrero
            Case "03"
                Return marzo
            Case "04"
                Return abril
            Case "05"
                Return mayo
            Case "06"
                Return junio
            Case "07"
                Return julio
            Case "08"
                Return agosto
            Case "09"
                Return septiembre
            Case "10"
                Return octubre
            Case "11"
                Return noviembre
            Case "12"
                Return diciembre
        End Select


        Return 1
    End Function

    Public Function vigencia_Padron(ruta_padron As String, padron As Integer)
        Dim fecha_padron As String = ""

        'SIRCIP: periodo aaaamm de la primera fila de datos (la cabecera es opcional)
        If padron = 9 Then
            Dim meses() As String = {"Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"}
            For Each linea As String In File.ReadLines(ruta_padron).Take(2)
                Dim c() As String = sircip_campos(linea)
                If c IsNot Nothing Then
                    Dim mes As Integer = CInt(c(0).Substring(4, 2))
                    If mes >= 1 And mes <= 12 Then Return meses(mes - 1) & " " & c(0).Substring(0, 4)
                End If
            Next
            Return ""
        End If

        'variables para leer linea por linea el archivo
        Dim readText() As String = File.ReadAllLines(ruta_padron)
        Dim s As String
        Dim contador As Integer
        contador = 0


        For Each s In readText
            contador = contador + 1
            'CONTADOR ES LA LINEA DEL ARCHIVO DONDE ESTA LA FECHA Y PADRON ES EL NUMERO QUE PASO COMO PARAMETRO PARA EL NUEVO PADRON

            'TOMO LA VIGENCIA DEL PADRON DE TUCUMAN 176
            If contador = 5 And padron = 1 Then
                If Len(s) > 31 Then
                    fecha_padron = s.Substring(21, s.Count - 21)
                End If
            End If

            'TOMO LA VIGENCIA DEL PADRON DE TUCUMAN 116
            If contador = 6 And padron = 2 Then
                Dim anio As String = ""
                Dim mes As String = ""
                Dim mes_palabras As String = ""
                If Len(s) > 29 Then
                    anio = s.Substring(24, 4)
                    mes = s.Substring(28, 2)
                End If

                Select Case mes
                    Case "01"
                        mes_palabras = "Enero"
                    Case "02"
                        mes_palabras = "Febrero"
                    Case "03"
                        mes_palabras = "Marzo"
                    Case "04"
                        mes_palabras = "Abril"
                    Case "05"
                        mes_palabras = "Mayo"
                    Case "06"
                        mes_palabras = "Junio"
                    Case "07"
                        mes_palabras = "Julio"
                    Case "08"
                        mes_palabras = "Agosto"
                    Case "09"
                        mes_palabras = "Septiembre"
                    Case "10"
                        mes_palabras = "Octubre"
                    Case "11"
                        mes_palabras = "Noviembre"
                    Case "12"
                        mes_palabras = "Diciembre"
                End Select
                fecha_padron = mes_palabras & " " & anio
            End If

            'TOMO LA VIGENCIA DEL PADRON DE CABA
            If contador = 4 And padron = 3 Then
                Dim anio As String = ""
                Dim mes As String = ""
                Dim mes_palabras As String = ""
                If Len(s) > 16 Then
                    anio = s.Substring(13, 4)
                    mes = s.Substring(11, 2)
                End If
                Select Case mes
                        Case "01"
                            mes_palabras = "Enero"
                        Case "02"
                            mes_palabras = "Febrero"
                        Case "03"
                            mes_palabras = "Marzo"
                        Case "04"
                            mes_palabras = "Abril"
                        Case "05"
                            mes_palabras = "Mayo"
                        Case "06"
                            mes_palabras = "Junio"
                        Case "07"
                            mes_palabras = "Julio"
                        Case "08"
                            mes_palabras = "Agosto"
                        Case "09"
                            mes_palabras = "Septiembre"
                        Case "10"
                            mes_palabras = "Octubre"
                        Case "11"
                            mes_palabras = "Noviembre"
                        Case "12"
                            mes_palabras = "Diciembre"
                    End Select
                    fecha_padron = mes_palabras & " " & anio
                End If

                'TOMO LA VIGENCIA DEL PADRON DE BS AS PERC
                If contador = 4 And padron = 4 Then
                Dim anio As String = ""
                Dim mes As String = ""
                Dim mes_palabras As String = ""
                If Len(s) > 17 Then
                    anio = s.Substring(15, 4)
                    mes = s.Substring(13, 2)
                End If
                Select Case mes
                        Case "01"
                            mes_palabras = "Enero"
                        Case "02"
                            mes_palabras = "Febrero"
                        Case "03"
                            mes_palabras = "Marzo"
                        Case "04"
                            mes_palabras = "Abril"
                        Case "05"
                            mes_palabras = "Mayo"
                        Case "06"
                            mes_palabras = "Junio"
                        Case "07"
                            mes_palabras = "Julio"
                        Case "08"
                            mes_palabras = "Agosto"
                        Case "09"
                            mes_palabras = "Septiembre"
                        Case "10"
                            mes_palabras = "Octubre"
                        Case "11"
                            mes_palabras = "Noviembre"
                        Case "12"
                            mes_palabras = "Diciembre"
                    End Select
                    fecha_padron = mes_palabras & " " & anio
                End If

            'TOMO LA VIGENCIA DEL PADRON DE BS AS RET
            If contador = 4 And padron = 5 Then
                Dim anio As String = ""
                Dim mes As String = ""
                Dim mes_palabras As String = ""
                If Len(s) > 17 Then
                    anio = s.Substring(15, 4)
                    mes = s.Substring(13, 2)
                End If
                Select Case mes
                    Case "01"
                        mes_palabras = "Enero"
                    Case "02"
                        mes_palabras = "Febrero"
                    Case "03"
                        mes_palabras = "Marzo"
                    Case "04"
                        mes_palabras = "Abril"
                    Case "05"
                        mes_palabras = "Mayo"
                    Case "06"
                        mes_palabras = "Junio"
                    Case "07"
                        mes_palabras = "Julio"
                    Case "08"
                        mes_palabras = "Agosto"
                    Case "09"
                        mes_palabras = "Septiembre"
                    Case "10"
                        mes_palabras = "Octubre"
                    Case "11"
                        mes_palabras = "Noviembre"
                    Case "12"
                        mes_palabras = "Diciembre"
                End Select
                fecha_padron = mes_palabras & " " & anio
            End If

            'TOMO LA VIGENCIA DEL PADRON DE FORMOSA
            If contador = 1 And padron = 7 Then
                Dim separador() As String

                If Len(s) > 20 Then
                    separador = Split(s, "|")
                    fecha_padron = separador(2)
                End If
            End If



            'VALIDO SI ES EL PADRON DE SANTA FE
            If contador = 2 And padron = 8 Then
                Dim separador() As String
                separador = Split(s, ";")
                If UBound(separador) >= 2 Then
                    Dim d_desde As String = separador(1).Trim()
                    Dim d_hasta As String = separador(2).Trim()
                    fecha_padron = d_desde.Substring(4, 4) + "-" + d_desde.Substring(2, 2) + "-" + d_desde.Substring(0, 2) + " " + d_hasta.Substring(4, 4) + "-" + d_hasta.Substring(2, 2) + "-" + d_hasta.Substring(0, 2)
                End If
            End If
            'VALIDO SI ES EL PADRON DE SANTA FE
            If contador = 2 And padron = 8 Then
                Dim separador() As String
                separador = Split(s, ";")
                If UBound(separador) >= 2 Then
                    Dim d_desde As String = separador(1).Trim()
                    Dim d_hasta As String = separador(2).Trim()
                    fecha_padron = d_desde.Substring(4, 4) + "-" + d_desde.Substring(2, 2) + "-" + d_desde.Substring(0, 2) + " " + d_hasta.Substring(4, 4) + "-" + d_hasta.Substring(2, 2) + "-" + d_hasta.Substring(0, 2)
                End If
            End If
            'VALIDO SI ES EL PADRON DE SANTA FE
            If contador = 1 And padron = 8 Then
                Dim separador() As String
                separador = Split(s, ";")
                If UBound(separador) >= 8 Then
                    frmPrincipal.cmdProcesa_Padron_SANTAFE.Enabled = True
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_SANTAFE.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_SANTAFE.Enabled = False
                End If
            End If
        Next

        Return fecha_padron

    End Function


    Public Sub Valida_padron_correcto(ruta_padron As String, padron As Integer)
        Dim fecha_padron As String

        'VALIDO SI ES EL PADRON SIRCIP (primera fila de datos, con o sin cabecera)
        If padron = 9 Then
            If File.ReadLines(ruta_padron).Take(2).Any(Function(l) sircip_campos(l) IsNot Nothing) Then
                frmPrincipal.cmdProcesa_Padron_SIRCIP.Enabled = True
            Else
                MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                frmPrincipal.txtPadron_SIRCIP.Text = ""
                frmPrincipal.txtFecha_Padron_SIRCIP.Text = ""
                frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                frmPrincipal.txtRegistroNro.Text = ""
                frmPrincipal.txtCantidad_registros.Text = ""
                frmPrincipal.cmdProcesa_Padron_SIRCIP.Enabled = False
            End If
            Exit Sub
        End If
        'variables para leer linea por linea el archivo
        Dim readText() As String = File.ReadAllLines(ruta_padron)
        Dim s As String
        Dim contador As Integer
        contador = 0


        For Each s In readText
            contador += 1

            'VALIDO SI ES EL PADRON TUCUMAN 176
            If contador = 2 And padron = 1 Then
                If Len(s) > 67 Then
                    If s.Substring(58, 9) = "RG 176/10" Then
                        frmPrincipal.cmdProcesa_Padron_TUC_176.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_TUC_176.Text = ""
                        frmPrincipal.txtFecha_Padron_TUC_176.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_TUC_176.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_TUC_176.Text = ""
                    frmPrincipal.txtFecha_Padron_TUC_176.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_TUC_176.Enabled = False
                End If
            End If


            'VALIDO SI ES EL PADRON TUCUMAN 116
            If contador = 2 And padron = 2 Then
                If Len(s) > 23 Then
                    If s.Substring(23, 9) = "RG 116/10" Then
                        frmPrincipal.cmdProcesa_Padron_TUC_116.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_TUC_116.Text = ""
                        frmPrincipal.txtFecha_Padron_TUC_116.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_TUC_116.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_TUC_116.Text = ""
                    frmPrincipal.txtFecha_Padron_TUC_116.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_TUC_116.Enabled = False
                End If
            End If

            'VALIDO SI ES EL PADRON CABA
            If contador = 5 And padron = 3 Then
                If Len(s) > 23 Then
                    If s.Substring(8, 1) = ";" And s.Substring(17, 1) = ";" And s.Substring(26, 1) = ";" Then
                        frmPrincipal.cmdProcesa_Padron_CABA.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_CABA.Text = ""
                        frmPrincipal.txtFecha_Padron_CABA.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_CABA.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_CABA.Text = ""
                    frmPrincipal.txtFecha_Padron_CABA.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_CABA.Enabled = False
                End If
            End If


            'VALIDO SI ES EL PADRON BS AS PERCEPCION
            If contador = 5 And padron = 4 Then
                If Len(s) > 23 Then
                    If s.Substring(0, 1) = "P" And s.Substring(1, 1) = ";" And s.Substring(10, 1) = ";" Then
                        frmPrincipal.cmdProcesa_Padron_BSAS_PERC.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_BSAS_PERC.Text = ""
                        frmPrincipal.txtFecha_Padron_BSAS_PERC.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_BSAS_PERC.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_BSAS_PERC.Text = ""
                    frmPrincipal.txtFecha_Padron_BSAS_PERC.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_BSAS_PERC.Enabled = False
                End If
            End If


            'VALIDO SI ES EL PADRON BS AS RETENCION
            If contador = 5 And padron = 5 Then
                If Len(s) > 23 Then
                    If s.Substring(0, 1) = "R" And s.Substring(1, 1) = ";" And s.Substring(10, 1) = ";" Then
                        frmPrincipal.cmdProcesa_Padron_BSAS_RET.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_BSAS_RET.Text = ""
                        frmPrincipal.txtFecha_Padron_BSAS_RET.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_BSAS_RET.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_BSAS_RET.Text = ""
                    frmPrincipal.txtFecha_Padron_BSAS_RET.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_BSAS_RET.Enabled = False
                End If
            End If




            'VALIDO SI ES EL PADRON DE RIESGO DE SALTA
            If contador = 1 And padron = 6 Then
                If Len(s) > 23 Then
                    If s.Substring(0, 4) = "CUIT" Then
                        frmPrincipal.cmdProcesa_Padron_SALTA.Enabled = True
                    Else
                        MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        frmPrincipal.txtPadron_Salta.Text = ""
                        frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                        frmPrincipal.txtRegistroNro.Text = ""
                        frmPrincipal.txtCantidad_registros.Text = ""
                        frmPrincipal.cmdProcesa_Padron_SALTA.Enabled = False
                    End If
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_Salta.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_SALTA.Enabled = False
                End If
            End If


            'VALIDO SI ES EL PADRON DE FORMOSA
            If contador = 1 And padron = 7 Then
                Dim separador() As String
                separador = Split(s, "|")
                'MessageBox.Show(separador(0))

                If UBound(separador) = 14 Then
                    frmPrincipal.cmdProcesa_Padron_FORMOSA.Enabled = True
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_Formosa.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_FORMOSA.Enabled = False
                End If

            End If


            'VALIDO SI ES EL PADRON DE SANTA FE
            If contador = 2 And padron = 8 Then
                Dim separador() As String
                separador = Split(s, ";")
                If UBound(separador) >= 2 Then
                    Dim d_desde As String = separador(1).Trim()
                    Dim d_hasta As String = separador(2).Trim()
                    fecha_padron = d_desde.Substring(4, 4) + "-" + d_desde.Substring(2, 2) + "-" + d_desde.Substring(0, 2) + " " + d_hasta.Substring(4, 4) + "-" + d_hasta.Substring(2, 2) + "-" + d_hasta.Substring(0, 2)
                End If
            End If
            'VALIDO SI ES EL PADRON DE SANTA FE
            If contador = 1 And padron = 8 Then
                Dim separador() As String
                separador = Split(s, ";")
                If UBound(separador) >= 8 Then
                    frmPrincipal.cmdProcesa_Padron_SANTAFE.Enabled = True
                Else
                    MessageBox.Show("PADRON SELECCIONADO INCORRECTO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    frmPrincipal.txtPadron_SANTAFE.Text = ""
                    frmPrincipal.txtNombre_Padron_a_Procesar.Text = ""
                    frmPrincipal.txtRegistroNro.Text = ""
                    frmPrincipal.txtCantidad_registros.Text = ""
                    frmPrincipal.cmdProcesa_Padron_SANTAFE.Enabled = False
                End If
            End If
        Next
    End Sub


    'Tabla oficial SIRCIP (FAQ Comarb Evento 290): letra -> alicuota %
    Private ReadOnly sircip_letras As String = "ABCDEFGHIJKLMNOPQRSTUVWX"
    Private ReadOnly sircip_alicuotas() As String = {"0.00", "0.01", "0.05", "0.10", "0.20", "0.30", "0.40", "0.50", "0.60", "0.70", "0.80", "1.00", "1.20", "1.40", "1.50", "1.60", "1.80", "2.00", "2.50", "3.00", "3.50", "4.00", "4.50", "5.00"}

    'Devuelve {periodo, cuit, jurisdiccion_sede, crc, letra, alicuota, campo7} o Nothing si la linea no es un registro valido.
    'Se parsea desde los extremos porque la razon social puede traer comas.
    Public Function sircip_campos(s As String) As String()
        Dim c() As String = s.Trim().Split(","c)
        If c.Length < 7 Then Return Nothing
        Dim n As Integer = c.Length
        Dim periodo As String = c(0).Trim()
        Dim cuit As String = c(1).Trim()
        Dim jur As String = c(n - 4).Trim()
        Dim crc As String = c(n - 3).Trim()
        Dim letra As String = c(n - 2).Trim().ToUpper()
        Dim campo7 As String = c(n - 1).Trim()
        If Not System.Text.RegularExpressions.Regex.IsMatch(periodo, "^\d{6}$") Then Return Nothing
        If Not System.Text.RegularExpressions.Regex.IsMatch(cuit, "^\d{11}$") Then Return Nothing
        If Not System.Text.RegularExpressions.Regex.IsMatch(jur, "^\d{1,10}$") Then Return Nothing
        If Not System.Text.RegularExpressions.Regex.IsMatch(crc, "^\d{1,5}$") Then Return Nothing
        If Not System.Text.RegularExpressions.Regex.IsMatch(campo7, "^\d{25}$") Then Return Nothing
        If letra.Length <> 1 OrElse sircip_letras.IndexOf(letra) < 0 Then Return Nothing
        Return {periodo, cuit, jur, crc, letra, sircip_alicuotas(sircip_letras.IndexOf(letra)), campo7}
    End Function

    Public Sub ultimos_padrones_cargados()
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        Dim command As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_tucuman_padron", MyCon)
        Dim command2 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_tucuman_coef", MyCon)
        Dim command3 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_caba_padron ", MyCon)
        Dim command4 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_bsas_padron_percepcion", MyCon)
        Dim command5 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_bsas_padron_retencion", MyCon)
        Dim command6 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_salta_padron_riesgo", MyCon)
        Dim command7 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_formosa_padron", MyCon)

        Dim command8 As OdbcCommand = New OdbcCommand("select max(fecha_desde) from web.iibb_santafe_padron", MyCon)
        Dim reader8 As OdbcDataReader = command8.ExecuteReader()
        reader8.Read()
        frmPrincipal.txt_SantaFe_Ultima.Text = reader8(0).ToString()

        Dim command9 As OdbcCommand = New OdbcCommand("select max(periodo) from web.iibb_sircip_padron", MyCon)
        Dim reader9 As OdbcDataReader = command9.ExecuteReader()
        reader9.Read()
        frmPrincipal.txt_SIRCIP_Ultima.Text = reader9(0).ToString()


        Dim reader As OdbcDataReader = command.ExecuteReader()
        reader.Read()
        Dim reader2 As OdbcDataReader = command2.ExecuteReader()
        reader2.Read()
        Dim reader3 As OdbcDataReader = command3.ExecuteReader()
        reader3.Read()
        Dim reader4 As OdbcDataReader = command4.ExecuteReader()
        reader4.Read()
        Dim reader5 As OdbcDataReader = command5.ExecuteReader()
        reader5.Read()
        Dim reader6 As OdbcDataReader = command6.ExecuteReader()
        reader6.Read()
        Dim reader7 As OdbcDataReader = command7.ExecuteReader()
        reader7.Read()

        frmPrincipal.txt_TUC_176_ultima.Text = reader(0).ToString()
        frmPrincipal.txt_TUC_116_ultima.Text = reader2(0).ToString()
        frmPrincipal.txt_bsas_CABA_ultima.Text = reader3(0).ToString()
        frmPrincipal.txt_bsas_PERC_ultima.Text = reader4(0).ToString()
        frmPrincipal.txt_bsas_RET_ultima.Text = reader5(0).ToString()
        frmPrincipal.txt_Salta_Ultima.Text = reader6(0).ToString()
        frmPrincipal.txt_Formosa_Ultima.Text = reader7(0).ToString()

    End Sub
End Module



