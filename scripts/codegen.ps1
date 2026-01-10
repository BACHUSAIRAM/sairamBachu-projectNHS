param(
    [string]$Url = 'https://www.northumbria.nhs.uk/',
    [string]$Target = 'csharp'
)

Write-Host "Starting Playwright codegen for $Url (target: $Target)"
Write-Host "If the Playwright CLI opens a browser, interact with the site and copy the generated code into your Page Object method."

# Launch Playwright codegen in C# mode
playwright codegen $Url --target $Target

Write-Host "When finished, close the codegen window and paste the generated code into your POM method."