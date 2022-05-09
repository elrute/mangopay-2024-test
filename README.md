# Mangopay Technical Test

## Introduction
*PLEASE READ CAREFULLY THE FOLLOWING README ENTIRELY AS EACH INSTRUCTION IS IMPORTANT*.

Moreover, this README is written in markdown. So we use formatting that can be useful to understand some keypoints. 

Thus, don't hesitate to use a tool like VS Code or other to preview it.


## Before you start
- Clone the repository from the bundle, using  
`git clone -b master tech-test-v2.bundle tech-test`  
tech-test behaves like a classic git repository. You can commit, rebase your commits, etc.  
- Make a separate commit for each step
- When you are done, from your repository, execute the following command:  
`git bundle create firstname.lastname.bundle master`
- You can check the content of your bundle using  
`git bundle verify firstname.lastname.bundle`  
The ouput should look like:
    ```firstname.lastname.bundle is okay
    The bundle contains this ref:
    d99f1f1e0cef92c2b493dc44ee48e14488ba2fee refs/heads/master
    The bundle records a complete history.
    ```
    Your bundle will be unbundled using the following command:  
`git fetch ../firstname.lastname.bundle master:candidate/firstname.lastname`
- Send your bundle to the recruiter

## Technical context
At your disposal, you have a `Payment.Core` project which describes the interface of the model and service classes you will have to **implement or fix**.  
- **Existing interfaces** in this project (*Payment.Core)* should not need to be modified.  
- But you are free to add new things in this project if you need to
- You are also free to remove, modify or add whatever you want in the solution if you feel it is needed.

You also have a `Payment.Test` project which describes all the unit tests that have to pass, divided in steps. It also allows to understand better what should do the application.

## Functional context
This solution should be able to manage users as described in `IUserService`. Which means to:
- Create users
- Delete users
- Get a user
- Add friendship between two users
- Get the common friends between two users
- Get the shortest route (if exists) between one users and another one through their mutual friends

This solution should also be able to manage the wallets of users as described in `IWalletService`. Which means to:
- Create a wallet
- Get a wallet
- Contribute to a wallet, which means two things. First increment the amount on the wallet. Second add a `Share` in it which represents the user contribution in this wallet. Moreover, **a contribution to a wallet has to be made in the same currency**

## What is expected from you

### Mandatory
1. Make all the tests from **Step1.UserServiceTests** work. 
> *#Tips: The current implementation might not be the good one! You might want to change/remove/add some lines*
2. Pay attention to the code. Aren't there code smells ? Couldn't we do better ? 
> **#Tips: The code should be designed for extensibility and have low implementation coupling**.
3. Make all the tests from **Step2.WalletServiceTests** work

### Facultative
4. Make all the tests from **Step3.GetConnectionTests** work

For each step, please make a specific commit.
