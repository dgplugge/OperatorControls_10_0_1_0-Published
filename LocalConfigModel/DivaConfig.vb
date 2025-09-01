Imports HelperClasses

Public Class DivaConfig

    Private Shared mXMLInfo As Dynamic = Nothing
    Public Shared ReadOnly Property XMLInfo As Dynamic
        Get
            If mXMLInfo Is Nothing Then mXMLInfo = New Dynamic("DivaScan")
            Return mXMLInfo
        End Get
    End Property


    Private Shared mDivaRoot = Nothing
    Public Shared Property DivaRoot As String
        Get
            If mDivaRoot Is Nothing Then
                If LocalConfigDatabase.LocalConfig.KeyExists("DivaRoot") Then
                    mDivaRoot = LocalConfigDatabase.LocalConfig.GetValue("DivaRoot")
                Else
                    If XMLInfo.Exists("DivaRoot") Then
                        mDivaRoot = XMLInfo.GetSetting("DivaRoot")
                    Else
                        mDivaRoot = "D:\"
                    End If
                End If
                LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", mDivaRoot)
            End If
            Return mDivaRoot
        End Get
        Set(ByVal value As String)
            mDivaRoot = value
            LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", value)
        End Set
    End Property


End Class
