Imports System.IO
Imports System
Imports System.Data.Odbc

Public Class frmPrincipal
    Private Sub cmdCarga_Padron_TUC_176_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_TUC_176.Click

        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_TUC_176.Text = path
        End If



        'cargo la vigencia del padron en el txt
        txtFecha_Padron_TUC_176.Text = vigencia_Padron(txtPadron_TUC_176.Text, 1)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_TUC_176.Text)
        txtCantidad_registros.Text = lista.LongLength - 7 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 7

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "TUCUMAN 176"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_TUC_176.Text, 1)

    End Sub

    Private Sub cmdCarga_Padron_TUC_116_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_TUC_116.Click

        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_TUC_116.Text = path
        End If

        'cargo la vigencia del padron en el txt
        txtFecha_Padron_TUC_116.Text = vigencia_Padron(txtPadron_TUC_116.Text, 2)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_TUC_116.Text)
        txtCantidad_registros.Text = lista.LongLength - 5 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 5

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "TUCUMAN 116"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_TUC_116.Text, 2)
    End Sub

    Private Sub cmdCarga_Padron_SALTA_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_SALTA.Click
        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_Salta.Text = path
        End If

        'cargo la vigencia del padron en el txt
        'txtFecha_Padron_TUC_116.Text = vigencia_Padron(txtPadron_TUC_116.Text, 2)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_Salta.Text)
        txtCantidad_registros.Text = lista.LongLength - 1 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 1

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "SALTA RIESGO"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_Salta.Text, 6)
    End Sub

    Private Sub cmdProcesa_Padron_TUC_176_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_TUC_176.Click
        Dim cuit As String
        Dim excluido As String
        Dim tipo_contribuyente As String
        Dim fecha_desde As String
        Dim fecha_hasta As String
        Dim tasa As String

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_TUC_176.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String

        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'MessageBox.Show(s)
            If Len(s) > 194 Then
                If s.Substring(0, 4) <> "CUIT" Then
                    'cuento los registros que va a ir insertando para la barra de progreso
                    contador = contador + 1

                    'obtengo los valores para el insert
                    cuit = s.Substring(0, 11)
                    excluido = s.Substring(13, 1)
                    tipo_contribuyente = s.Substring(16, 2)
                    fecha_desde = s.Substring(20, 8)
                    fecha_hasta = s.Substring(30, 8)
                    'tasa = s.Substring(191, 6).Trim

                    'reemplazo los "-----" por 0
                    If s.Substring(191, 6).Trim = "-----" Then
                        tasa = 0
                    Else
                        tasa = s.Substring(191, 6).Trim
                    End If

                    'voy acumulando los insert
                    query_acumulada = query_acumulada + "insert into web.iibb_tucuman_padron values ('" + cuit + "','" + excluido + "','" + tipo_contribuyente + "','" + fecha_desde + "','" + fecha_hasta + "','" + tasa + "');"

                    'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
                    If contador Mod 500 = 0 Then
                        sql.CommandText = query_acumulada
                        sql.ExecuteNonQuery()
                        'despues de insertar limpio la variable donde acumulo
                        query_acumulada = ""
                        'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
                    End If


                    ProgressBar1.Value = contador
                    txtRegistroNro.Text = contador
                    txtRegistroNro.Refresh()

                    'MessageBox.Show(Len(s))
                    'MessageBox.Show(s)
                    'MessageBox.Show(cuit)
                    'MessageBox.Show(excluido)
                    'MessageBox.Show(tipo_contribuyente)
                    'MessageBox.Show(fecha_desde)
                    'MessageBox.Show(fecha_hasta)
                    'MessageBox.Show(tasa)
                End If
            End If
        Next

        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If
        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")

    End Sub

    Private Sub cmdProcesa_Padron_TUC_116_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_TUC_116.Click
        Dim cuit As String
        Dim excluido As String
        Dim alicuota As String
        Dim fecha_desde As String
        Dim fecha_hasta As String
        Dim tasa As String

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_TUC_116.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String

        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'MessageBox.Show(Len(s))
            If Len(s) > 188 Then
                If s.Substring(0, 4) <> "CUIT" Then
                    'cuento los registros que va a ir insertando para la barra de progreso
                    contador = contador + 1

                    'obtengo los valores para el insert
                    cuit = s.Substring(0, 11)
                    excluido = s.Substring(13, 1)
                    'alicuota = s.Substring(16, 6)

                    'reemplazo los "-.----" por 0 en la alicuota
                    If s.Substring(16, 6).Trim = "-.----" Then
                        alicuota = 0
                    Else
                        alicuota = s.Substring(16, 6).Trim
                    End If


                    fecha_desde = s.Substring(24, 6) & "01"
                    fecha_hasta = s.Substring(24, 6) & ultimo_dia_mes(s.Substring(28, 2))
                    'tasa = s.Substring(184, 5).Trim

                    'reemplazo los "-----" por 0 en la tasa
                    If s.Substring(184, 5).Trim = "-----" Then
                        tasa = 0
                    Else
                        tasa = s.Substring(184, 5).Trim
                    End If

                    query_acumulada = query_acumulada + "insert into web.iibb_tucuman_coef values ('" + cuit + "','" + excluido + "','" + alicuota + "','" + fecha_desde + "','" + fecha_hasta + "','" + tasa + "');"

                    If contador Mod 500 = 0 Then
                        sql.CommandText = query_acumulada
                        sql.ExecuteNonQuery()
                        'despues de insertar limpio la variable donde acumulo
                        query_acumulada = ""
                        'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
                    End If


                    'actualizo el valor de la barra de progreso y el txt donde dice la cantidad
                    ProgressBar1.Value = contador
                    txtRegistroNro.Text = contador
                    txtRegistroNro.Refresh()


                    'MessageBox.Show(Len(s))
                    'MessageBox.Show(s)
                    'MessageBox.Show(cuit)
                    'MessageBox.Show(excluido)
                    'MessageBox.Show(alicuota)
                    'MessageBox.Show(fecha_desde)
                    'MessageBox.Show(fecha_hasta)
                    'MessageBox.Show(tasa)
                End If
                End If
        Next

        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If

        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCarga_Padron_CABA_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_CABA.Click
        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_CABA.Text = path
        End If

        'cargo la vigencia del padron en el txt
        txtFecha_Padron_CABA.Text = vigencia_Padron(txtPadron_CABA.Text, 3)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_CABA.Text)
        txtCantidad_registros.Text = lista.LongLength - 0 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 0

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "CABA"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_CABA.Text, 3)
    End Sub

    Private Sub cmdProcesa_Padron_CABA_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_CABA.Click
        Dim cuit As String
        Dim fecha_desde As String
        Dim fecha_hasta As String
        Dim tipo_contribuyente As String
        Dim alicuota_percepcion As Single
        Dim alicuota_retencion As Single

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_CABA.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String


        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'cuento los registros que va a ir insertando para la barra de progreso
            contador = contador + 1

            'obtengo los valores para el insert
            cuit = s.Substring(27, 11)
            fecha_desde = s.Substring(13, 4) & s.Substring(11, 2) & s.Substring(9, 2)
            fecha_hasta = s.Substring(22, 4) & s.Substring(20, 2) & s.Substring(18, 2)
            tipo_contribuyente = s.Substring(39, 1)
            alicuota_percepcion = s.Substring(45, 4)
            alicuota_retencion = s.Substring(50, 4)

            'voy acumulando los insert
            query_acumulada = query_acumulada + "insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric);"

            'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                'despues de insertar limpio la variable donde acumulo
                query_acumulada = ""
                'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
            End If

            'actualizo el valor de la barra de progreso y el txt donde dice la cantidad
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador
            txtRegistroNro.Refresh()


            'MessageBox.Show(Len(s))
            'MessageBox.Show(s)
            'MessageBox.Show(cuit)
            'MessageBox.Show(fecha_desde)
            'MessageBox.Show(fecha_hasta)
            'MessageBox.Show(tipo_contribuyente)
            'MessageBox.Show(alicuota_percepcion)
            'MessageBox.Show(alicuota_retencion)

        Next


        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If

        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCarga_Padron_BSAS_PERC_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_BSAS_PERC.Click
        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_BSAS_PERC.Text = path
        End If

        'cargo la vigencia del padron en el txt
        txtFecha_Padron_BSAS_PERC.Text = vigencia_Padron(txtPadron_BSAS_PERC.Text, 4)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_BSAS_PERC.Text)
        txtCantidad_registros.Text = lista.LongLength - 0 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 0

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "BS AS PERCEPCION"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_BSAS_PERC.Text, 4)
    End Sub

    Private Sub frmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'DESACTIVO LOS BOTONES DE PROCESAR HASTA QUE NO CARGUEN UN PADRON PARA QUE NO DE ERROR
        cmdProcesa_Padron_TUC_176.Enabled = False
        cmdProcesa_Padron_TUC_116.Enabled = False
        cmdProcesa_Padron_CABA.Enabled = False
        cmdProcesa_Padron_BSAS_PERC.Enabled = False
        cmdProcesa_Padron_BSAS_RET.Enabled = False
        cmdProcesa_Padron_SALTA.Enabled = False
        cmdProcesa_Padron_FORMOSA.Enabled = False
        cmdProcesa_Padron_SANTAFE.Enabled = False
        cmdProcesa_Padron_SIRCIP.Enabled = False
        rdb_Trim1.Checked = True


    End Sub

    Private Sub cmdProcesa_Padron_BSAS_PERC_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_BSAS_PERC.Click
        Dim cuit As String
        Dim fecha_desde As String
        Dim fecha_hasta As String
        Dim tipo_contribuyente As String
        Dim alicuota As Single
        Dim grupo As Single

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_BSAS_PERC.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String


        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'cuento los registros que va a ir insertando para la barra de progreso
            contador = contador + 1

            'obtengo los valores para el insert
            cuit = s.Substring(29, 11)
            fecha_desde = s.Substring(15, 4) & s.Substring(13, 2) & s.Substring(11, 2)
            fecha_hasta = s.Substring(24, 4) & s.Substring(22, 2) & s.Substring(20, 2)
            tipo_contribuyente = s.Substring(41, 1)
            alicuota = s.Substring(47, 4)
            grupo = s.Substring(52, 2)

            'voy acumulando los insert
            query_acumulada = query_acumulada + "insert into web.iibb_bsas_padron_percepcion values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota & "',',','.')::numeric, replace('" & grupo & "',',','.')::numeric);"

            'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                'despues de insertar limpio la variable donde acumulo
                query_acumulada = ""
                'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
            End If

            'actualizo el valor de la barra de progreso y el txt donde dice la cantidad
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador
            txtRegistroNro.Refresh()


            'MessageBox.Show(Len(s))
            'MessageBox.Show(s)
            'MessageBox.Show(cuit)
            'MessageBox.Show(fecha_desde)
            'MessageBox.Show(fecha_hasta)
            'MessageBox.Show(tipo_contribuyente)
            'MessageBox.Show(alicuota)
            'MessageBox.Show(grupo)

        Next


        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If

        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCarga_Padron_BSAS_RET_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_BSAS_RET.Click
        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_BSAS_RET.Text = path
        End If

        'cargo la vigencia del padron en el txt
        txtFecha_Padron_BSAS_RET.Text = vigencia_Padron(txtPadron_BSAS_RET.Text, 5)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_BSAS_RET.Text)
        txtCantidad_registros.Text = lista.LongLength - 0 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 0

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "BS AS RETENCION"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_BSAS_RET.Text, 5)
    End Sub

    Private Sub cmdProcesa_Padron_BSAS_RET_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_BSAS_RET.Click
        Dim cuit As String
        Dim fecha_desde As String
        Dim fecha_hasta As String
        Dim tipo_contribuyente As String
        Dim alicuota As Single
        Dim grupo As Single

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_BSAS_RET.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String


        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'cuento los registros que va a ir insertando para la barra de progreso
            contador = contador + 1

            'obtengo los valores para el insert
            cuit = s.Substring(29, 11)
            fecha_desde = s.Substring(15, 4) & s.Substring(13, 2) & s.Substring(11, 2)
            fecha_hasta = s.Substring(24, 4) & s.Substring(22, 2) & s.Substring(20, 2)
            tipo_contribuyente = s.Substring(41, 1)
            alicuota = s.Substring(47, 4)
            grupo = s.Substring(52, 2)

            'voy acumulando los insert
            query_acumulada = query_acumulada + "insert into web.iibb_bsas_padron_retencion values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota & "',',','.')::numeric, replace('" & grupo & "',',','.')::numeric);"

            'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                'despues de insertar limpio la variable donde acumulo
                query_acumulada = ""
                'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
            End If

            'actualizo el valor de la barra de progreso y el txt donde dice la cantidad
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador
            txtRegistroNro.Refresh()


            'MessageBox.Show(Len(s))
            'MessageBox.Show(s)
            'MessageBox.Show(cuit)
            'MessageBox.Show(fecha_desde)
            'MessageBox.Show(fecha_hasta)
            'MessageBox.Show(tipo_contribuyente)
            'MessageBox.Show(alicuota)
            'MessageBox.Show(grupo)

        Next


        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If

        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCargar_Ultimos_Padrones_Click(sender As Object, e As EventArgs) Handles cmdCargar_Ultimos_Padrones.Click
        ultimos_padrones_cargados()
    End Sub

    Private Sub cmdProcesa_Padron_SALTA_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_SALTA.Click
        Dim separador() As String
        Dim cuit As String = ""
        Dim actividades_economicas As String = ""
        Dim nivel_riesgo As String = ""
        Dim fecha_desde As String = ""
        Dim fecha_hasta As String = ""

        Dim anio_actual As String
        anio_actual = Year(Now).ToString()

        If rdb_Trim1.Checked = True Then
            fecha_desde = anio_actual + "-01-01"
            fecha_hasta = anio_actual + "-03-31"
        End If
        If rdb_Trim2.Checked = True Then
            fecha_desde = anio_actual + "-04-01"
            fecha_hasta = anio_actual + "-06-30"
        End If
        If rdb_Trim3.Checked = True Then
            fecha_desde = anio_actual + "-07-01"
            fecha_hasta = anio_actual + "-09-30"
        End If
        If rdb_Trim4.Checked = True Then
            fecha_desde = anio_actual + "-10-01"
            fecha_hasta = anio_actual + "-12-31"
        End If


        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_Salta.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String

        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'MessageBox.Show(s)
            If Len(s) > 15 Then
                If s.Substring(0, 4) <> "CUIT" Then
                    'cuento los registros que va a ir insertando para la barra de progreso
                    contador = contador + 1

                    separador = Split(s, vbTab)

                    'obtengo los valores para el insert
                    cuit = separador(0)
                    actividades_economicas = separador(2)
                    nivel_riesgo = separador(3)


                    'voy acumulando los insert
                    query_acumulada = query_acumulada + "insert into web.iibb_salta_padron_riesgo values ('" + cuit + "','" + actividades_economicas + "','" + nivel_riesgo + "','" + fecha_desde + "','" + fecha_hasta + "');"


                    'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
                    If contador Mod 500 = 0 Then
                        sql.CommandText = query_acumulada
                        sql.ExecuteNonQuery()
                        'despues de insertar limpio la variable donde acumulo
                        query_acumulada = ""
                        'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
                    End If


                    ProgressBar1.Value = contador
                    txtRegistroNro.Text = contador
                    txtRegistroNro.Refresh()

                    'MessageBox.Show(Len(s))
                    'MessageBox.Show(s)
                    'MessageBox.Show(cuit)
                    'MessageBox.Show(excluido)
                    'MessageBox.Show(tipo_contribuyente)
                    'MessageBox.Show(fecha_desde)
                    'MessageBox.Show(fecha_hasta)
                    'MessageBox.Show(tasa)
                End If
            End If
        Next

        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If
        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCarga_Padron_FORMOSA_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_FORMOSA.Click
        'cuandro de dialogo para seleccionar el archivo
        'Call ShowDialog.
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        ' Test result.
        If result = Windows.Forms.DialogResult.OK Then
            ' Get the file name.
            Dim path As String = OpenFileDialog1.FileName
            Try
                ' Read in text.
                Dim text As String = File.ReadAllText(path)

                ' For debugging.
                'Me.Text = text.Length.ToString
            Catch ex As Exception
                ' Report an error.
                Me.Text = "Error"
            End Try

            'asigno el nombre del archivo seleccionado CON SU RUTA al textbox del ARCHIVO
            txtPadron_Formosa.Text = path
        End If



        'cargo la vigencia del padron en el txt
        txtFecha_Padron_FORMOSA.Text = vigencia_Padron(txtPadron_Formosa.Text, 7)

        'cuenta cantidad de registros
        Dim lista As String()
        lista = File.ReadAllLines(txtPadron_Formosa.Text)
        txtCantidad_registros.Text = lista.LongLength - 0 'Resto las filas que son titulos

        'pongo la progressbar en 0
        ProgressBar1.Value = 0
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = lista.LongLength - 0

        'pongo en el texbox el nombre del padron que voy a procesar
        txtNombre_Padron_a_Procesar.Text = "FORMOSA"

        'pongo en cero el textbox de que registro va
        txtRegistroNro.Text = 0

        'valido si el padron es correcto
        Valida_padron_correcto(txtPadron_Formosa.Text, 7)
    End Sub

    Private Sub cmdProcesa_Padron_FORMOSA_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_FORMOSA.Click
        Dim cuit As String
        Dim fecha_desde As String
        Dim riesgo_fiscal As String
        Dim alicuota_percepcion As String
        Dim alicuota_retencion As String
        Dim separador() As String

        Dim contador As Integer
        contador = 0

        'abro la conexion para el insert
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()

        'variables para leer linea por linea el archivo
        Dim path As String = txtPadron_Formosa.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim s As String


        Dim query_acumulada As String
        query_acumulada = ""

        For Each s In readText
            'cuento los registros que va a ir insertando para la barra de progreso
            contador = contador + 1

            'obtengo los valores para el insert
            separador = Split(s, "|")
            cuit = separador(0)
            fecha_desde = separador(2) + "01"
            riesgo_fiscal = separador(4)
            alicuota_percepcion = separador(6)
            alicuota_retencion = separador(5)


            'voy acumulando los insert
            query_acumulada = query_acumulada + "insert into web.iibb_formosa_padron values ('" + cuit + "','" + fecha_desde + "'::date,'" + riesgo_fiscal + "','" + alicuota_percepcion + "'::numeric,'" + alicuota_retencion + "'::numeric);"


            'cada 500 registros entra y hace el los 500 insert acumulados en la variable (esto para no hacer el insert registro por registro)
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                'despues de insertar limpio la variable donde acumulo
                query_acumulada = ""
                'MessageBox.Show("insert into web.iibb_caba_padron values ('" + cuit + "','" + fecha_desde + "','" + fecha_hasta + "','" + tipo_contribuyente + "',replace('" & alicuota_percepcion & "',',','.')::numeric, replace('" & alicuota_retencion & "',',','.')::numeric)")
            End If

            'actualizo el valor de la barra de progreso y el txt donde dice la cantidad
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador
            txtRegistroNro.Refresh()


            'MessageBox.Show(Len(s))
            'MessageBox.Show(s)
            'MessageBox.Show(cuit)
            'MessageBox.Show(fecha_desde)
            'MessageBox.Show(fecha_hasta)
            'MessageBox.Show(tipo_contribuyente)
            'MessageBox.Show(alicuota)
            'MessageBox.Show(grupo)

        Next


        ''inserto los que quedaron acumulados sin insertar porque no llego a los 500
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If

        'una vez que hizo todos los insert cierro la conexion
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub


    Private Sub cmdCarga_Padron_SANTAFE_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_SANTAFE.Click
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        If result = Windows.Forms.DialogResult.OK Then
            Dim path As String = OpenFileDialog1.FileName
            txtPadron_SANTAFE.Text = path
            txtFecha_Padron_SANTAFE.Text = vigencia_Padron(path, 8)
            Dim lista As String() = File.ReadAllLines(path)
            txtCantidad_registros.Text = (lista.LongLength - 1).ToString()
            ProgressBar1.Value = 0
            ProgressBar1.Minimum = 0
            ProgressBar1.Maximum = CInt(lista.LongLength)
            txtNombre_Padron_a_Procesar.Text = "SANTA FE"
            txtRegistroNro.Text = "0"
            Valida_padron_correcto(path, 8)
        End If
    End Sub

    Private Sub cmdProcesa_Padron_SANTAFE_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_SANTAFE.Click
        Dim cuit, fecha_desde, fecha_hasta, tipo_contrib, alc_perc, alc_ret, s As String
        Dim separador() As String
        Dim contador As Integer = 0
        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()
        Dim path As String = txtPadron_SANTAFE.Text
        Dim readText() As String = File.ReadAllLines(path)
        Dim query_acumulada As String = ""
        For Each s In readText
            If s.Trim() = "" Then Continue For
            contador += 1
            separador = Split(s, ";")
            If contador = 1 Then Continue For
            cuit = separador(3).Trim()
            Dim d_desde As String = separador(1).Trim()
            Dim d_hasta As String = separador(2).Trim()
            fecha_desde = d_desde.Substring(4, 4) + "-" + d_desde.Substring(2, 2) + "-" + d_desde.Substring(0, 2)
            fecha_hasta = d_hasta.Substring(4, 4) + "-" + d_hasta.Substring(2, 2) + "-" + d_hasta.Substring(0, 2)
            tipo_contrib = separador(4).Trim()
            alc_perc = separador(7).Trim().Replace(",", ".")
            alc_ret = separador(8).Trim().Replace(",", ".")
            query_acumulada += "INSERT INTO web.iibb_santafe_padron VALUES ('" + cuit + "', '" + fecha_desde + "'::date, '" + fecha_hasta + "'::date, '" + tipo_contrib + "', " + alc_perc + "::numeric, " + alc_ret + "::numeric);"
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                query_acumulada = ""
            End If
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador.ToString()
            txtRegistroNro.Refresh()
        Next
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub

    Private Sub cmdCarga_Padron_SIRCIP_Click(sender As Object, e As EventArgs) Handles cmdCarga_Padron_SIRCIP.Click
        Dim result As DialogResult = OpenFileDialog1.ShowDialog()
        If result = Windows.Forms.DialogResult.OK Then
            Dim path As String = OpenFileDialog1.FileName
            txtPadron_SIRCIP.Text = path
            txtFecha_Padron_SIRCIP.Text = vigencia_Padron(path, 9)
            Dim lista As String() = File.ReadAllLines(path)
            Dim cantidad As Integer = lista.Count(Function(l) sircip_campos(l) IsNot Nothing)
            txtCantidad_registros.Text = cantidad.ToString()
            ProgressBar1.Value = 0
            ProgressBar1.Minimum = 0
            ProgressBar1.Maximum = cantidad
            txtNombre_Padron_a_Procesar.Text = "SIRCIP"
            txtRegistroNro.Text = "0"
            Valida_padron_correcto(path, 9)
        End If
    End Sub

    Private Sub cmdProcesa_Padron_SIRCIP_Click(sender As Object, e As EventArgs) Handles cmdProcesa_Padron_SIRCIP.Click
        Dim readText() As String = File.ReadAllLines(txtPadron_SIRCIP.Text)

        'valido todo el archivo antes de insertar: solo se tolera la cabecera (linea 1) y lineas vacias
        Dim registros As New List(Of String())
        For i As Integer = 0 To readText.Length - 1
            If readText(i).Trim() = "" Then Continue For
            Dim c() As String = sircip_campos(readText(i))
            If c Is Nothing Then
                If i = 0 Then Continue For
                MessageBox.Show("Linea " & (i + 1) & " invalida, no se inserto nada:" & vbCrLf & readText(i), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If
            registros.Add(c)
        Next

        Dim MyCon As New Odbc.OdbcConnection()
        MyCon.ConnectionString = Secrets.EscorialConnectionString
        Dim sql As OdbcCommand = MyCon.CreateCommand()
        MyCon.Open()
        Dim contador As Integer = 0
        Dim query_acumulada As String = ""
        For Each c As String() In registros
            contador += 1
            'campos ya validados (solo digitos / letra A-X), sin riesgo de inyeccion
            query_acumulada += "INSERT INTO web.iibb_sircip_padron (periodo, cuit, jurisdiccion_sede, crc, letra_alicuota, alicuota, campo7) VALUES ('" + c(0) + "', '" + c(1) + "', '" + c(2) + "', '" + c(3) + "', '" + c(4) + "', " + c(5) + ", '" + c(6) + "') ON CONFLICT (periodo, cuit) DO NOTHING;"
            If contador Mod 500 = 0 Then
                sql.CommandText = query_acumulada
                sql.ExecuteNonQuery()
                query_acumulada = ""
            End If
            ProgressBar1.Value = contador
            txtRegistroNro.Text = contador.ToString()
            txtRegistroNro.Refresh()
        Next
        If query_acumulada <> "" Then
            sql.CommandText = query_acumulada
            sql.ExecuteNonQuery()
        End If
        MyCon.Close()
        MessageBox.Show("Listo")
    End Sub
End Class