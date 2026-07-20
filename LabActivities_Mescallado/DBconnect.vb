Imports mysql.data.mysqlclient
Module DBconnect
    Public cn As New mysqlconnection
    Public cmd As New mysqlcommand
    Public dr As New mysqldatareader
    Public sql As String

    Public connection()
    cn.close()
        cn.connectionstring = ""
        cn.open()
        msgbox("Connection Successful")
    End sub
End Module
