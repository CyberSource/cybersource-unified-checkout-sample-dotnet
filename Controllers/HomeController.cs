using System.Diagnostics;
using System.Text.Json;
using CyberSource.Api;
using CyberSource.Client;
using CyberSource.Model;
using Microsoft.AspNetCore.Mvc;
using Unified_Checkout_DotNet.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

namespace Unified_Checkout_DotNet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Checkout()
        {
            Debug.WriteLine("Initiating Request to get Unified Checkout capture Context");
            // Call the .NET CyberSource SDK to generate the Unified Checkout Capture context Key

            ViewBag.Jwt = "eyJraWQiOiJ6dSIsImFsZyI6IlJTMjU2In0.eyJmbHgiOnsicGF0aCI6Ii9mbGV4L3YyL3Rva2VucyIsImRhdGEiOiJWVjdidnpKOUc2YnVET05CM2NZcFh4QUFFQVF0VDNCcllhV2YvVS8yQXdMQW50YlErMERzc2taQXdNTWxnNmJFaTV3ckFLOTFpWEcrdU1tTW5lSk4wdzRsUjNzTnM3aXRGUTRvWFRLZ09uSGt1akoralZlOGszUzhxUldQUzZjWUNDNUtuSGRjT0V0VlpReEhTOUE2U0tabGtzdzFxczgrYUdGbjdTTG5FK3ZDL2s2Q0Y3U1NXVGNkUGwyZWFaelNaRlZQIiwib3JpZ2luIjoiaHR0cHM6Ly90ZXN0ZmxleC5jeWJlcnNvdXJjZS5jb20iLCJqd2siOnsia3R5IjoiUlNBIiwiZSI6IkFRQUIiLCJ1c2UiOiJlbmMiLCJuIjoic3ktSWZYWnBpLU1YbThUOUdzbFFLUEVmQ3RaeENrYzJDUEFGWDR4cWd6cGRkS3NxTWY1UmFXMWVQSW9XOXJla0pFdlpnWEJlN3RKc2NnSWFEaFVyS2czUW40UnpoUGRiRkpQV05jdHNQUUdNMHlBZmFEY2xqQjVFWGtlXzFuNnY5MzR6Vi0wZlZVOGx6Z3Fnc0xncXRWT2dsb1B5X3VPVWpIbmtJNkVHbXlCU1lhenVfeElzbVpTdlFzSDdYa29tWXRIbnhuX2M3ZWhWdFZPeFo4MXFoeExWUGZxdFFmZ3FBaTNKRjVLaEswOG0taWNkby1PUkxaRnF6RGt4bEVDc2dJMXo2SF95emN2aTF0N3RocEZYV2JDTlMxUTdBbTQ1ekgyU0RBdlp4ZG9jcmVEaE9qTGhFTjdXMEVvVTQ1U04zY3A0R0Y0N2NBbGpHSHlvT0hYM0xRIiwia2lkIjoiMDdKYXVHVEFiVTc1MEJPNDM4UFN6VEhhVHlGVkRwdkYifX0sImN0eCI6W3siZGF0YSI6eyJhbGxvd2VkUGF5bWVudFR5cGVzIjpbIkNIRUNLIiwiQ0xJQ0tUT1BBWSIsIlBBTkVOVFJZIl0sInBheW1lbnRDb25maWd1cmF0aW9ucyI6eyJTUkNWSVNBIjp7Im9yaWdpbiI6Imh0dHBzOi8vc2FuZGJveC1hc3NldHMuc2VjdXJlLmNoZWNrb3V0LnZpc2EuY29tIiwicGF0aCI6Ii9jaGVja291dC13aWRnZXQvcmVzb3VyY2VzL2pzL3NyYy1pLWFkYXB0ZXIvdmlzYVNkay5qcz92MiIsInBhbkVuY3J5cHRpb25LZXkiOnsia3R5IjoiUlNBIiwiZSI6IkFRQUIiLCJ1c2UiOiJlbmMiLCJraWQiOiJXMFBaOFZYVVZFQlU5NUpPNlpEWTEzc3E1Si1keFRuNTZmSWJEWDZObWMzWmo5V3FjIiwibiI6InNaUEl1c0RmN3lRbm5oQmtVOW11MTRWT08zQ3J1aTNiN3JBZjJLWWVvYlVSbVhBMTdiMUpYOWpnMENkLXZncG11eVRyeEJVU2MtNGIwLVVQZ1N3R0ZxUFdVcHgwOEV4cXJ3UERPdkZvakJvdTJ3bHlxOGJjeTBVcy1CZmVDelNFNWxNVmRTWFRYWFhjTnF1LXFiMjJqQ0NDSkFMcHhzQXJzYm9NT1hzTGVkaDNNNFhOUTVYR0F0UmY3Yi0tdVRZNURyOUtMWXlVdlpLQW5ZMDRNS0pQRU81NFlpSUZNNURUQWhOT21zMDg5amRNZHgtVVJJS0pqUFUyLVJwSEcxdThMQ0cwMjhSVElwUHNOYlJhbnVTNVRBWV96bHhEZ2IxaEtKMzZZYlpFTkhMZzlQWFRCaGRPTWxVOTBEVExsZmNiTFRhLUQ3RGdsakFhV0N1dnpMUGFHdyJ9LCJwYXJhbWV0ZXJzIjp7InNyY0luaXRpYXRvcklkIjoiSkZDWjhRVk9KQTc2TlhaNjhGWkQyMVJZSXhqM3lQWmRpVXhrZE51aWJCbHhnd2FQNCIsInNyY2lEcGFJZCI6IjJjM2Q2N2NiLWVhMmEtNGY1Zi04ZTdjLWYxZTk5YjY0NTdmOSIsInNyY2lUcmFuc2FjdGlvbklkIjoiZTY1NmIxMzItNmM5Ny00N2FkLTllZGQtN2EzZmEyZTc3MTNlIiwiZHBhVHJhbnNhY3Rpb25PcHRpb25zIjp7ImRwYUxvY2FsZSI6ImVuX1VTIiwicGF5bG9hZFR5cGVJbmRpY2F0b3IiOiJGVUxMIiwicmV2aWV3QWN0aW9uIjoiY29udGludWUiLCJkcGFBY2NlcHRlZEJpbGxpbmdDb3VudHJpZXMiOltdLCJkcGFBY2NlcHRlZFNoaXBwaW5nQ291bnRyaWVzIjpbIlVTIiwiR0IiXSwiZHBhQmlsbGluZ1ByZWZlcmVuY2UiOiJBTEwiLCJkcGFTaGlwcGluZ1ByZWZlcmVuY2UiOiJBTEwiLCJjb25zdW1lck5hbWVSZXF1ZXN0ZWQiOnRydWUsImNvbnN1bWVyRW1haWxBZGRyZXNzUmVxdWVzdGVkIjp0cnVlLCJjb25zdW1lclBob25lTnVtYmVyUmVxdWVzdGVkIjp0cnVlLCJtZXJjaGFudENvdW50cnlDb2RlIjoiVVMiLCJjdXN0b21JbnB1dERhdGEiOnsiY2hlY2tvdXRPcmNoZXN0cmF0b3IiOiJtZXJjaGFudCJ9LCJ0cmFuc2FjdGlvbkFtb3VudCI6eyJ0cmFuc2FjdGlvbkFtb3VudCI6IjIxLjAwIiwidHJhbnNhY3Rpb25DdXJyZW5jeUNvZGUiOiJVU0QifSwicGF5bWVudE9wdGlvbnMiOnsiZHBhRHluYW1pY0RhdGFUdGxNaW51dGVzIjoxNSwiZHBhUGFuUmVxdWVzdGVkIjpmYWxzZSwiZHluYW1pY0RhdGFUeXBlIjoiQ0FSRF9BUFBMSUNBVElPTl9DUllQVE9HUkFNX0xPTkdfRk9STSJ9fX19LCJTUkNNQVNURVJDQVJEIjp7Im9yaWdpbiI6Imh0dHBzOi8vc2FuZGJveC5zcmMubWFzdGVyY2FyZC5jb20iLCJwYXRoIjoiL3Nkay9zcmNzZGsubWFzdGVyY2FyZC5qcyIsInBhbkVuY3J5cHRpb25LZXkiOnsia3R5IjoiUlNBIiwiZSI6IkFRQUIiLCJ1c2UiOiJlbmMiLCJraWQiOiIyMDIzMDIwNzIyMzUyMS1zYW5kYm94LWZwYW4tZW5jcnlwdGlvbi1zcmMtbWFzdGVyY2FyZC1pbnQiLCJrZXlfb3BzIjpbImVuY3J5cHQiLCJ3cmFwS2V5Il0sImFsZyI6IlJTQS1PQUVQLTI1NiIsIm4iOiJ0MDZJOHNqbFMtcnJzN3VDYWdIOGV2b2V1bWFSb3ZLemlaU0k5UzJOOUlEUTl0VzJQYXBmUmE5TGMxS3ZlRUJEVnMyN1BraGtVNU95SGdQMGlFalR1S1Zwdmg1OVQ0bGEtbUJTSWxzN1VlY1VRTExhMFdrbWJ0TDdqTmRsdEE1ZnE3QWhjQXI1cWNhOTg4cXJMZDdJeXI5RTBDM1R4YlQ5dG8xaVFjcHo4b2NaT0RSWG9pZEZBbk9WTDVZR0ZtbHNyZURiSjRWaHNpMHBBZGNjUWNpbC15ZFNndXJLQi1ycUtwcGI5ZXBvbXU0UVVoMzM4MkN2OE5vYlltRjNvczhuR0dnR1AtY3lYbzBuc0tjUEFnZnJsUXpvczdxSHhVT3JGZTJ4X2xaMUcxQUUtWHJrcnhqQnlzOXE1M0dNUlNOQ1E4Yy1fbWNGOXBicTRIWUJzLXZENVEifSwicGFyYW1ldGVycyI6eyJzcmNpVHJhbnNhY3Rpb25JZCI6ImU2NTZiMTMyLTZjOTctNDdhZC05ZWRkLTdhM2ZhMmU3NzEzZSIsInNyY2lEcGFJZCI6IjJjM2Q2N2NiLWVhMmEtNGY1Zi04ZTdjLWYxZTk5YjY0NTdmOSIsInNyY0luaXRpYXRvcklkIjoiODQ0ZjdlM2QtMDdmMC00NGIxLWEyMzctZTY0MjQ0NGUwNTEyIiwiZHBhVHJhbnNhY3Rpb25PcHRpb25zIjp7InRyYW5zYWN0aW9uVHlwZSI6IlBVUkNIQVNFIiwiZHBhTG9jYWxlIjoiZW5fVVMiLCJkcGFBY2NlcHRlZFNoaXBwaW5nQ291bnRyaWVzIjpbIlVTIiwiR0IiXSwiY29uc3VtZXJFbWFpbEFkZHJlc3NSZXF1ZXN0ZWQiOnRydWUsImNvbnN1bWVyUGhvbmVOdW1iZXJSZXF1ZXN0ZWQiOnRydWUsInRyYW5zYWN0aW9uQW1vdW50Ijp7InRyYW5zYWN0aW9uQW1vdW50IjoiMjEuMDAiLCJ0cmFuc2FjdGlvbkN1cnJlbmN5Q29kZSI6IlVTRCJ9LCJkcGFBY2NlcHRlZEJpbGxpbmdDb3VudHJpZXMiOltdLCJkcGFCaWxsaW5nUHJlZmVyZW5jZSI6IkZVTEwiLCJkcGFTaGlwcGluZ1ByZWZlcmVuY2UiOiJGVUxMIiwiY29uc3VtZXJOYW1lUmVxdWVzdGVkIjp0cnVlLCJwYXlsb2FkVHlwZUluZGljYXRvciI6IkZVTEwiLCJwYXltZW50T3B0aW9ucyI6eyJkeW5hbWljRGF0YVR5cGUiOiJDQVJEX0FQUExJQ0FUSU9OX0NSWVBUT0dSQU1fU0hPUlRfRk9STSJ9fX19LCJTUkNBTUVYIjp7Im9yaWdpbiI6Imh0dHBzOi8vcXd3dy5hZXhwLXN0YXRpYy5jb20iLCJwYXRoIjoiL2FrYW1haS9yZW1vdGVjb21tZXJjZS9zY3JpcHRzL2FtZXhTREstMS4wLjAuanMiLCJwYW5FbmNyeXB0aW9uS2V5Ijp7Imt0eSI6IlJTQSIsImUiOiJBUUFCIiwidXNlIjoiZW5jIiwia2lkIjoic3JjLWFtZXgtY2FyZC1lbmMtMjAyNiIsImFsZyI6IlJTQS1PQUVQLTI1NiIsIm4iOiJwWk1rZXBpRjlOczhBMGdCWENYaTBXV3Nmdlk5clI1RUl0ekZtdXRGRWQ2UUcwci1WRi1JQmFEU2QzT3VEd1RUZHN5RHJJWHhxRHl5SzRabWd5MjdDN2lPZ1hmLU5mZkQtT1Q5bG5VTE4xXzFrc2tHRE5kSEtRZUV3YWxLQms2SE9xMUJkZlBqT2ZOSDlaYnpNLUdudkx1anNaQkswem95aEJwZ2lmaHlHTjdIZ01GYUJlclN6V3lPRDhpUDJkQ0RHM2QxMjFGSWdub3BpdUtmZ1BpYjJmRmpCMEh5YkQ5dUdnQ2hxZGtibGI4Q2NranBlYmljNkVuZ2NzaU5iVHdQcC1Pa2kyaUM3UVpFSWM5ZnV6SjVIaWVvQlZfcWFreV9QX2pSQlFKRGZJOGEydWVoMFRob2tuWU5EUHpleUZXV0JlNmZid0tuVmNPSWloNzdZcXdhNHlsdzNNUlZuUmdXMzFTQkNfSjBZWHlTMmdMV0xjd1QxTWFIZDRZd1VtbjduNVlZZlhqTmtMODlfZnJwNzJzci1KaVBuZkxQcG9DbThQcmJlMlZxMndWeGQyNzRtR3lfcjdLal9acjBjdTBoaVN6bWNOcVltZ0hMbzFRNzhSeFppeUoxY2dZTmlfLURBZHpycTd0bGdGRHp4dVlMdEFVSFhnWmt1TGVVLXdDTCJ9LCJwYXJhbWV0ZXJzIjp7InNyY2lUcmFuc2FjdGlvbklkIjoiZTY1NmIxMzItNmM5Ny00N2FkLTllZGQtN2EzZmEyZTc3MTNlIiwic3JjSW5pdGlhdG9ySWQiOiI4ZWMyYzg4OC02NGNjLTRlZmMtOTE3NS1iMzM3NDUyYjI4YzgiLCJkcGFEYXRhIjp7ImRwYU5hbWUiOiJnbG9uZGhlQHZpc2EuY29tIiwiZHBhTG9nb1VyaSI6Imh0dHBzOi8vZGV2ZWxvcGVyLmN5YmVyc291cmNlLmNvbSIsImRwYVByZXNlbnRhdGlvbk5hbWUiOiJnbG9uZGhlQHZpc2EuY29tIiwiZHBhVXJpIjoiaHR0cHM6Ly9kZXZlbG9wZXIuY3liZXJzb3VyY2UuY29tIn0sImRwYVRyYW5zYWN0aW9uT3B0aW9ucyI6eyJkcGFMb2NhbGUiOiJlbl9VUyIsImRwYUFjY2VwdGVkQmlsbGluZ0NvdW50cmllcyI6W10sImRwYUFjY2VwdGVkU2hpcHBpbmdDb3VudHJpZXMiOlsiVVMiLCJHQiJdLCJkcGFCaWxsaW5nUHJlZmVyZW5jZSI6IkFMTCIsImRwYVNoaXBwaW5nUHJlZmVyZW5jZSI6IkFMTCIsImNvbnN1bWVyTmFtZVJlcXVlc3RlZCI6dHJ1ZSwiY29uc3VtZXJFbWFpbEFkZHJlc3NSZXF1ZXN0ZWQiOnRydWUsImNvbnN1bWVyUGhvbmVOdW1iZXJSZXF1ZXN0ZWQiOnRydWUsInJldmlld0FjdGlvbiI6ImNvbnRpbnVlIiwidGhyZWVEc1ByZWZlcmVuY2UiOiJOT05FIn19fX0sImNhcHR1cmVNYW5kYXRlIjp7InNob3dDb25maXJtYXRpb25TdGVwIjp0cnVlLCJiaWxsaW5nVHlwZSI6IkZVTEwiLCJyZXF1ZXN0RW1haWwiOnRydWUsInJlcXVlc3RQaG9uZSI6dHJ1ZSwicmVxdWVzdFNoaXBwaW5nIjp0cnVlLCJzaGlwVG9Db3VudHJpZXMiOlsiVVMiLCJHQiJdLCJzaG93QWNjZXB0ZWROZXR3b3JrSWNvbnMiOnRydWV9LCJvcmRlckluZm9ybWF0aW9uIjp7ImFtb3VudERldGFpbHMiOnsidG90YWxBbW91bnQiOiIyMS4wMCIsImN1cnJlbmN5IjoiVVNEIn19LCJ0YXJnZXRPcmlnaW5zIjpbImh0dHBzOi8vbG9jYWxob3N0OjY1MzA5Il0sImlmcmFtZXMiOnsibWNlIjoiL21jZS9tY2UuaHRtbCIsImJ1dHRvbnMiOiIvYnV0dG9ubGlzdC9idXR0b25saXN0Lmh0bWwiLCJzcmMiOiIvc2VjdXJlLXJlbW90ZS1jb21tZXJjZS9zcmMuaHRtbCIsImN0cCI6Ii9jdHAvY3RwLmh0bWwiLCJnb29nbGVwYXkiOiIvZ29vZ2xlcGF5L2dvb2dsZXBheS5odG1sIiwiYXBwbGVwYXkiOiIvYXBwbGVwYXkvYXBwbGVwYXkuaHRtbCIsInBhemUiOiIvcGF6ZS9wYXplLmh0bWwiLCJjaGVjayI6Ii9jaGVjay9jaGVjay5odG1sIn0sImNsaWVudFZlcnNpb24iOiIwLjIzIiwiY291bnRyeSI6IlVTIiwibG9jYWxlIjoiZW5fVVMiLCJhbGxvd2VkQ2FyZE5ldHdvcmtzIjpbIlZJU0EiLCJNQVNURVJDQVJEIiwiQU1FWCIsIkNBUk5FVCIsIkNBUlRFU0JBTkNBSVJFUyIsIkNVUCIsIkRJTkVSU0NMVUIiLCJESVNDT1ZFUiIsIkVGVFBPUyIsIkVMTyIsIkpDQiIsIkpDUkVXIiwiTUFEQSIsIk1BRVNUUk8iLCJNRUVaQSJdLCJjciI6Ik1yY1lvQWRmVk8zSjlsNlkxMHJIeHhOalpJcWdEbVBNYi1OMzZrbmctUEdyWjRhbGRYd3FDRDlGN1ZmWV80dWtvUzFpYkJWQlRJTkFfaGpsU1dRUTQ3YUVsSkpGV2VUX2d5OG9adEZCZldKajdUUWhtRDNPeEZHYjJFcU9TdGlTOGNzSngwcE4wZkJzVy1HSFpkMEE4UE5CUEZqLWVnOGhYWXhVU3F1V2VoY0wiLCJzZXJ2aWNlT3JpZ2luIjoiaHR0cHM6Ly90ZXN0dXAuY3liZXJzb3VyY2UuY29tIiwiY2xpZW50TGlicmFyeSI6Imh0dHBzOi8vdGVzdHVwLmN5YmVyc291cmNlLmNvbS91Yy92MS9hc3NldHMvMC4yMy4zL1NlY3VyZUFjY2VwdGFuY2UuanMiLCJsb2dnaW5nUGF0aCI6Ii91Yy92MS9sb2ctZXZlbnRzIiwiYXNzZXRzUGF0aCI6Ii91Yy92MS9hc3NldHMvMC4yMy4zIiwiY2xpZW50TGlicmFyeUludGVncml0eSI6InNoYTI1Ni1TVjlnVkNJVEY5NmlpM3B0dEZFM0paczk2V1FkZkpBNWR3b0dSUUl6VG1jXHUwMDNkIn0sInR5cGUiOiJnZGEtMC4xMC4wIn1dLCJpc3MiOiJGbGV4IEFQSSIsImV4cCI6MTc1OTM2MjI1NiwiaWF0IjoxNzU5MzYxMzU2LCJqdGkiOiJGQXhTTWNBSVFiNWhiTUoyIn0.bwT_LGYltn4yo9XSO7Ye0W7f8nCLSq_AA1fP57qGbPa7RRbZApkRweO0niU-Vs1oVHCjJ_HV1t0bM_1vj9sMGmWxXHWAyJGO3PgSAp4UbYuvKVpzL5sk89e3KIfu0C585MBGnYNkEo9HxrCCOJ_BNnUPHjsaoNh7e-_lXc-3J-WOcEInBtDU5h0fnqHAHBHd4K9QLmKgagWs_TbuFCTQKH-vvjb4d3DLJuvrpJJ1Uxv5YbNcxV5kmz_VAFz-xQFSeQW5yHn93Mv9I4ey-oQhfBjfWZL1veIE18Y6kzv9kkYjahsyMJAwwMHnETrL2Ktm7y8F7l_xxWGIgE-fKzRkJQ";
            ViewBag.scriptURL = "https://testup.cybersource.com/uc/v1/assets/0.23.3/SecureAcceptance.js";
            ViewBag.scriptIntegrity = "sha256-SV9gVCITF96ii3pttFE3JZs96WQdfJA5dwoGRQIzTmc=";


            /**
             *The following code compiles the capture context request for microform. 
             *It passess the list of card netwoks you wish to accept & payment types (card, check) the origination URL of the page you are embeding microform in
             * This demonstration showcases leveraging microform for card acceptance
             */

            // Unified Checkout parameters
            string clientVersion = "0.30";

            List<string> targetOrigins = new List<string>
    {
        "https://localhost:7053" // Update to your actual checkout page origin as needed
    };

            List<string> allowedCardNetworks = new List<string>
    {
        "VISA", "MASTERCARD", "AMEX", "CARNET", "CARTESBANCAIRES", "CUP",
        "DINERSCLUB", "DISCOVER", "EFTPOS", "ELO", "JCB", "JCREW", "MADA", "MAESTRO", "MEEZA"
    };

            List<string> allowedPaymentTypes = new List<string>
    {
        "APPLEPAY", "CHECK", "CLICKTOPAY", "GOOGLEPAY", "PANENTRY", "PAZE"
    };

            string country = "US";
            string locale = "en_US";
            string captureMandateBillingType = "FULL";
            bool captureMandateRequestEmail = true;
            bool captureMandateRequestPhone = true;
            bool captureMandateRequestShipping = true;

            List<string> captureMandateShipToCountries = new List<string> { "US", "GB" };
            bool captureMandateShowAcceptedNetworkIcons = true;

            var captureMandate = new Upv1capturecontextsCaptureMandate(
                BillingType: captureMandateBillingType,
                RequestEmail: captureMandateRequestEmail,
                RequestPhone: captureMandateRequestPhone,
                RequestShipping: captureMandateRequestShipping,
                ShipToCountries: captureMandateShipToCountries,
                ShowAcceptedNetworkIcons: captureMandateShowAcceptedNetworkIcons
            );

            var orderInformationAmountDetails = new Upv1capturecontextsOrderInformationAmountDetails(
                TotalAmount: "21.00",
                Currency: "USD"
            );

            var orderInformation = new Upv1capturecontextsOrderInformation(
                AmountDetails: orderInformationAmountDetails
            );

            var completeMandate = new Upv1capturecontextsCompleteMandate(
                Type: "CAPTURE",
                DecisionManager: false
            );

            var requestObj = new GenerateUnifiedCheckoutCaptureContextRequest(
                ClientVersion: clientVersion,
                TargetOrigins: targetOrigins,
                AllowedCardNetworks: allowedCardNetworks,
                AllowedPaymentTypes: allowedPaymentTypes,
                Country: country,
                Locale: locale,
                CaptureMandate: captureMandate,
                OrderInformation: orderInformation,
                CompleteMandate: completeMandate
            );



            try
            {
                Console.WriteLine("Creating Configuration");
                var configDictionary = new Configuration().GetConfiguration();

                Console.WriteLine("Creating client config");
                var clientConfig = new CyberSource.Client.Configuration(merchConfigDictObj: configDictionary);


                /**
                 * Initiating Request for capture context 
                 * 
                 */
                Console.WriteLine("Compiling api instance");
                var apiInstance = new UnifiedCheckoutCaptureContextApi(clientConfig);
                Console.WriteLine("Calling Sessions");
                string result = apiInstance.GenerateUnifiedCheckoutCaptureContext(requestObj);
                Debug.WriteLine(result);

                /**
                 * With the JWT Capture context response we will want to extrat the Javascript URL and the SRI value
                 * These values are passed dynamically into the application
                 */

                // Create an instance of JwtSecurityTokenHandler
                var handler = new JwtSecurityTokenHandler();

                // Read the JWT token
                var jsonToken = handler.ReadToken(result) as JwtSecurityToken;

                if (jsonToken != null)
                {
                    // Extract specific claims
                    var flxClaim = jsonToken.Claims.FirstOrDefault(claim => claim.Type == "flx");
                    var ctxClaim = jsonToken.Claims.FirstOrDefault(claim => claim.Type == "ctx");

                    if (flxClaim != null)
                    {
                        // Parse the "flx" claim as JSON
                        var flxData = JsonDocument.Parse(flxClaim.Value).RootElement;

                        // Extract specific properties from the "flx" claim
                        string path = flxData.GetProperty("path").GetString();
                        string data = flxData.GetProperty("data").GetString();
                        string origin = flxData.GetProperty("origin").GetString();

                        Console.WriteLine($"Path: {path}");
                        Console.WriteLine($"Data: {data}");
                        Console.WriteLine($"Origin: {origin}");
                    }

                    if (ctxClaim != null)
                    {

                        // Parse the "ctx" claim as JSON array
                        var ctxData = JsonDocument.Parse($"[{ctxClaim.Value}]").RootElement;

                        // Check if ctxData is an array
                        if (ctxData.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in ctxData.EnumerateArray())
                            {
                                var dataElement = item.GetProperty("data");
                                string clientLibraryIntegrity = dataElement.GetProperty("clientLibraryIntegrity").GetString();
                                string clientLibrary = dataElement.GetProperty("clientLibrary").GetString();

                                ViewBag.scriptIntegrity = clientLibraryIntegrity;

                                //setting client library URL
                                ViewBag.scriptURL = clientLibrary;

                                Console.WriteLine($"Client Library Integrity: {clientLibraryIntegrity}");
                                Console.WriteLine($"Client Library: {clientLibrary}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ctx claim is not in expected format");
                        }




                    }
                }
                else
                {
                    Console.WriteLine("Invalid JWT token.");
                }


                /**
                 * Note: The capture context ins a JWT data object and whose signature can be crytographically validated
                 * In order to ensure that the capture context is comming from the correct source, validation is recommended
                 */




                /**
                 * Here we are passing the appropriate paramiters to our page for rendering
                 * 1: the full Capture context resposne
                 * 2: the Javascript URL
                 * 3: The SRI Value
                 * 
                 */

                ViewBag.Jwt = result;

            }
            catch (Exception e)
            {
                Debug.WriteLine("Exception on calling the API: " + e.Message);

            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CompletePaymentResponse()
        {
            var response = Request.Form["response"];
            ViewBag.Response = response.ToString();
            Debug.WriteLine("adding resposen to viewbag: " + response );



            // Decode JWT body (payload)
            string jwtPayloadJson = null;
            if (!string.IsNullOrEmpty(response))
            {
                var parts = response.ToString().Split('.');
                if (parts.Length == 3)
                {
                    var payload = parts[1];
                    // Pad base64 string if needed
                    int mod4 = payload.Length % 4;
                    if (mod4 > 0)
                        payload += new string('=', 4 - mod4);
                    var bytes = System.Convert.FromBase64String(payload.Replace('-', '+').Replace('_', '/'));
                    jwtPayloadJson = System.Text.Encoding.UTF8.GetString(bytes);
                }
            }
            ViewBag.JwtPayloadJson = jwtPayloadJson;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class Configuration
    {
        // initialize dictionary object
        private readonly Dictionary<string, string> _configurationDictionary = new Dictionary<string, string>();

        public Dictionary<string, string> GetConfiguration()
        {
            _configurationDictionary.Add("authenticationType", "HTTP_SIGNATURE");
            _configurationDictionary.Add("merchantID", "testrest");
            _configurationDictionary.Add("merchantsecretKey", "yBJxy6LjM2TmcPGu+GaJrHtkke25fPpUX+UY6/L/1tE=");
            _configurationDictionary.Add("merchantKeyId", "08c94330-f618-42a3-b09d-e1e43be5efda");
            _configurationDictionary.Add("keysDirectory", "Resource");
            _configurationDictionary.Add("keyFilename", "testrest");
            _configurationDictionary.Add("runEnvironment", "apitest.cybersource.com");
            _configurationDictionary.Add("keyAlias", "testrest");
            _configurationDictionary.Add("keyPass", "testrest");
            _configurationDictionary.Add("timeout", "300000");

            return _configurationDictionary;
        }
    }


}
