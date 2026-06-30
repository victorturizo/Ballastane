# User story

This is the informal story I used to drive the build.

> As someone juggling a handful of things to do, I want to sign up and keep my own
> to-do list behind a login, so I can add, review, update and clear out my tasks
> without anyone else seeing them.

I picked tasks because it's small enough to actually finish well, but it still forces
the two things this exercise really cares about: a proper CRUD resource and a real
auth boundary around it. The "each task belongs to a user" part is what gives
authentication a reason to exist instead of being bolted on at the end.

What I wanted to be true once I was done (acceptance criteria, kept informal):

- I can register with an email and password, and log back in later.
- After logging in I only ever see my own tasks, never anyone else's.
- A task has a title, an optional description, a status (To Do / In Progress / Done)
  and a due date. Title is the only thing that's required.
- I can edit any of those fields and move the status along as the work progresses.
- I can delete a task I no longer care about.
- If I hit the task endpoints without a token, I get turned away (401).
- If I try to open a task that belongs to someone else, I get "not allowed" (403),
  not their data.

A few things I left out on purpose to keep the scope honest: no sharing tasks between
users, no roles or admin accounts, and no password-reset flow. They're the obvious next
steps, but none of them would really change the shape of the architecture, so they
weren't worth the time here.
