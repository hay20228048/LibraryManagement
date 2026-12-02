# Library Management API

## Start the API

These commands use the database and JWT settings you configured during the project. From the `LibraryManagement` folder, start PostgreSQL with `podman start library-postgres` if you use Podman. Then run the API.

```bash
env -u ConnectionStrings__Library DOTNET_ENVIRONMENT=Development \
  dotnet run --project src/Library.Api --no-launch-profile \
  -- --urls http://127.0.0.1:5080
```

Leave the API running. Open a second terminal for the requests below.

```bash
API=http://127.0.0.1:5080/api
```

`curl -i` shows the HTTP status and response. Run the commands in order. After each POST, use the `id` from its response in place of the example ID. For DELETE, use a separate practice record so you can keep the main author, book, and borrower for the loan test.

## Users and login

```bash
# Register a user — 201 Created
curl -i --json '{"name":"Practice User","email":"reader@example.com","password":"Maple-Shelf-47-Cloud"}' "$API/users"

# Log in — 200 OK
curl -i --json '{"email":"reader@example.com","password":"Maple-Shelf-47-Cloud"}' "$API/auth/login"
```

If the email is already registered, log in with that account or register with a different email. Copy only the `accessToken` value from the login response. Replace `1` with your user ID from registration.

```bash
TOKEN='paste_access_token_here'
AUTH="Authorization: Bearer $TOKEN"
USER_ID=1

# Get your user by ID — 200 OK
curl -i -H "$AUTH" "$API/users/$USER_ID"

# Update your profile — 200 OK
curl -i -X PUT -H "$AUTH" --json '{"name":"Updated User","email":"reader@example.com"}' "$API/users/$USER_ID"
```

Use the email you registered in the update request. An authenticated request for another user’s profile returns `403 Forbidden`. If your token expires, log in again and set `TOKEN` and `AUTH` again.

## Authors

```bash
# Create an author — 201 Created
curl -i -H "$AUTH" --json '{"name":"Practice Author","bio":"Author biography"}' "$API/authors"

# Get all authors — 200 OK
curl -i -H "$AUTH" "$API/authors"

AUTHOR_ID=1  # Replace with the ID from the POST response.

# Get an author by ID — 200 OK
curl -i -H "$AUTH" "$API/authors/$AUTHOR_ID"

# Update an author — 200 OK
curl -i -X PUT -H "$AUTH" --json '{"name":"Practice Author","bio":"Updated biography"}' "$API/authors/$AUTHOR_ID"

# Delete a separate test author with no books — 204 No Content
curl -i -X DELETE -H "$AUTH" "$API/authors/TEST_AUTHOR_ID"
```

## Books

Use the `AUTHOR_ID` from the Authors section. If the example ISBN already exists, use a different ISBN in both the create and update commands.

```bash
# Create a book — 201 Created
curl -i -H "$AUTH" --json "{\"title\":\"Practice Book\",\"isbn\":\"9780141439518\",\"publishedDate\":\"2002-12-31\",\"authorId\":$AUTHOR_ID}" "$API/books"

# Get all books — 200 OK
curl -i -H "$AUTH" "$API/books"

BOOK_ID=1  # Replace with the ID from the POST response.

# Get a book by ID — 200 OK
curl -i -H "$AUTH" "$API/books/$BOOK_ID"

# Update a book — 200 OK
curl -i -X PUT -H "$AUTH" --json "{\"title\":\"Updated Book\",\"isbn\":\"9780141439518\",\"publishedDate\":\"2002-12-31\",\"authorId\":$AUTHOR_ID}" "$API/books/$BOOK_ID"

# Delete a separate test book with no loan history — 204 No Content
curl -i -X DELETE -H "$AUTH" "$API/books/TEST_BOOK_ID"
```

## Borrowers

If the example email already exists, use a different email in both the create and update commands.

```bash
# Create a borrower — 201 Created
curl -i -H "$AUTH" --json '{"name":"Practice Borrower","email":"borrower@example.com","phone":"+962790000000"}' "$API/borrowers"

# Get all borrowers — 200 OK
curl -i -H "$AUTH" "$API/borrowers"

BORROWER_ID=1  # Replace with the ID from the POST response.

# Get a borrower by ID — 200 OK
curl -i -H "$AUTH" "$API/borrowers/$BORROWER_ID"

# Update a borrower — 200 OK
curl -i -X PUT -H "$AUTH" --json '{"name":"Practice Borrower","email":"borrower@example.com","phone":"+962790000001"}' "$API/borrowers/$BORROWER_ID"

# Delete a separate test borrower with no loan history — 204 No Content
curl -i -X DELETE -H "$AUTH" "$API/borrowers/TEST_BORROWER_ID"
```

## Loans

Use the `BOOK_ID` and `BORROWER_ID` you saved above.

```bash
# Borrow a book — 201 Created with returnDate set to null
curl -i -H "$AUTH" --json "{\"bookId\":$BOOK_ID,\"borrowerId\":$BORROWER_ID}" "$API/loans"

# Get all loans — 200 OK
curl -i -H "$AUTH" "$API/loans"

LOAN_ID=1  # Replace with the loan ID from the POST response.

# Get a loan by ID — 200 OK
curl -i -H "$AUTH" "$API/loans/$LOAN_ID"

# Return the book — 200 OK with a returnDate
curl -i -X PUT -H "$AUTH" "$API/loans/$LOAN_ID"
```

Try the same borrow request before returning the book. Expect `409 Conflict`. After the return, the same request can create a new loan with a new ID.

## Quick checks

- Get a record using an unused ID and expect `404 Not Found`.
- Get books without `-H "$AUTH"` and expect `401 Unauthorized`.
- Delete an author with books, or a book or borrower with loan history, and expect `409 Conflict`.
- If PostgreSQL reports a missing table, run the migration from `LibraryManagement`.

```bash
env -u ConnectionStrings__Library dotnet ef database update \
  --project src/Library.Infrastructure --startup-project src/Library.Api \
  -- --environment Development
```
