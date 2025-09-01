Imports System
Imports Topshelf

Module DivaWatcherServiceMain

    Sub Main()

        Try

            Dim exitCode = HostFactory.Run(Sub(configurator)
                                               configurator.Service(Of DivaWatcherCoreModel.DivaPathWatchInfo)(Sub(service)
                                                                                                                   service.ConstructUsing(Function(factory)
                                                                                                                                              Return New DivaWatcherCoreModel.DivaPathWatchInfo
                                                                                                                                          End Function)
                                                                                                                   service.WhenStarted(Function(notifier, hostcontrol) As Boolean
                                                                                                                                           Return notifier.Start(hostcontrol)
                                                                                                                                       End Function)
                                                                                                                   service.WhenStopped(Function(notifier, hostcontrol) As Boolean
                                                                                                                                           Return notifier.Stop(hostcontrol)
                                                                                                                                       End Function)
                                                                                                               End Sub)
                                               configurator.RunAsNetworkService
                                               configurator.SetServiceName("DivaWatcherInfo")
                                               configurator.SetDisplayName("Diva Watcher Info")
                                               configurator.SetDescription("Watching for new Diva")
                                               configurator.SetStartTimeout(New TimeSpan(0, 0, 30))
                                               configurator.DependsOnMsSql()
                                           End Sub)
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherStartupLog.txt", String.Format("{0}{1}", Environment.NewLine, exitCode.ToString()))

            Dim exitCodeValue As Integer = Convert.ChangeType(exitCode, exitCode.GetTypeCode)
            Environment.ExitCode = exitCodeValue
        Catch ex As Exception
            IO.File.AppendAllText("C:\Users\Public\Documents\DivaWatcherStartupLog.txt", String.Format("{0}{1}", Environment.NewLine, ex.ToString()))

        End Try


    End Sub

End Module
