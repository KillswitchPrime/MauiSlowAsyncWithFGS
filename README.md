# Unexpected Behaviours with Foreground Services in MAUI


## Issue Description

I start a Foreground Service (FGS) in my app. Then I start a potentially slow async call (maybe a API call). It takes too long, so I get bored, and swipe away the app.
But app still exists, because of the FGS. When the async call finishes, what exactly should happen? 

In this demo app, I have simulated a slow async call, and when it finishes, it navigates to a new page. 
This simulates a very common occurence of being taken to a stats screen following a completed API call with loads of data.
But if the app has been swiped, how can navigation happen? The answer is it doesn't, and instead an exception is thrown.
How should this be handled? Does every single navigation attempt need to be checked before initiated?

This is the exception created in this scenario: <img width="1272" height="717" alt="bilde" src="https://github.com/user-attachments/assets/76ced0c6-3be7-45b2-88d2-4642590fc019" />

Another weird quirk is with `DisplayPromptAsync()`, which is entirely ignored when the app is swiped. It is as if the code lines do not exist at all.
This does not really cause any issues at least.

## Repro steps
1. Launch the app
2. Navigate to the `ServiceControl` page and start the Foreground Service (need to allow notifications to see the notification in the top bar)
3. Navigate back to `HomePage` and click the "Start Slow Async Task" button
4. Within ten seconds open app explorer and swipe away the app
5. Wait until the delay finishes, and observe result
