' Name:     Software Usage Tracking
' Author:   Donald G Plugge
' Date:     6/4/2012
' Purpose:  Track the usage of various software packages by user and machine
Imports System.Xml.Linq
Imports HelperClasses

Public Class SoftwareUsage

    ' dgp rev 11/10/2011
    Private Shared mSoftwareUsageLogName = Nothing
    Public Shared ReadOnly Property SoftwareUsageLogName() As String
        Get
            If (mSoftwareUsageLogName Is Nothing) Then mSoftwareUsageLogName = String.Format("{0}.xml", "SoftwareUsage")
            Return mSoftwareUsageLogName
        End Get
    End Property

    ' dgp rev 11/10/2011
    'Public Shared ReadOnly Property SoftwareUsageLogFullSpec As String
    '    Get
    '        Return System.IO.Path.Combine(InstallInfo.GlobalLogServerPath, SoftwareUsageLogName)
    '    End Get
    'End Property

    'Private Shared mSoftwareUsageXElement As XElement
    'Public Shared Property SoftwareUsageXElement As XElement
    '    Get
    '        Try
    '            If System.IO.File.Exists(SoftwareUsageLogFullSpec) Then
    '                mSoftwareUsageXElement = XElement.Load(SoftwareUsageLogFullSpec)
    '            Else
    '                mSoftwareUsageXElement = New XElement("Packages", NewUsageLogElement)
    '            End If
    '        Catch ex As Exception

    '        End Try

    '        Return mSoftwareUsageXElement
    '    End Get
    '    Set(value As XElement)
    '        mSoftwareUsageXElement = value
    '    End Set
    'End Property

    Private Shared mMessage As String = ""
    Private Shared Function NewUsageLogElement() As XElement

        Try
            NewUsageLogElement =
                New XElement("SoftwareUsage",
                                  New XElement("Timestamp", New XAttribute("Runtime", DateTime.Now)),
                                  New XElement("Date", Now.Date.ToLongDateString),
                                  New XElement("Software", VerInfo.AssemblyFullInfo),
                                  New XElement("Machine", Environment.MachineName),
                                  New XElement("User", Environment.UserName))

        Catch ex As Exception
            mMessage = ex.Message
            NewUsageLogElement =
                New XElement("SoftwareUsage",
                                  New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                  New XElement("Error", ex.Message),
                                  New XElement("Date", Now.Date.ToLongDateString),
                                  New XElement("Machine", Environment.MachineName),
                                  New XElement("User", Environment.UserName))
        End Try

    End Function

    ' dgp rev 5/31/2011
    Public Shared Function UsageLogging() As Boolean

        'Dim LocalValid = False
        UsageLogging = False
        'Try
        '    Dim mMainTree As XElement

        '    mMainTree = SoftwareUsageXElement
        '    If System.IO.File.Exists(SoftwareUsageLogFullSpec) Then
        '        Dim lastEntry As XElement = mMainTree.Element("SoftwareUsage")
        '        lastEntry.AddBeforeSelf(NewUsageLogElement)
        '    End If
        '    If Utility.Create_Tree(InstallInfo.GlobalLogServerPath) Then
        '        mMainTree.Save(SoftwareUsageLogFullSpec)
        '    End If
        'Catch ex As Exception

        'End Try

    End Function

End Class
