On Parse Command Request

If the outstanding count is 0 we don't do anything

01. The configuration of Lieutenant or Leader is not actually relevant during the parsing of the logs for attendance. This comes into play for exports and reporting.
02. Ensure the directory for the combat log folder exists as well the lieutenant log folder exists (for data imports from other users)
	False: Stop processing and indicate to user the folder does not exist
03. Retrieve the list of .zevtc files (yes, I know others are possible but right now relying on just these in the original combat folder)
04. Retrieve the list of .gw2gca files (which would have been exported from other users)
05. Retrieve the previously processed files from the database to filter out what has already been parsed
	Failure: Stop processing as there is likely an issue with the databased. Indicate to user database issues
06. Generate the list of unique files separating into two lists. Check if the file from disk is already processed and if so, skip it and add the rest
07. Call the Parser to parse the ArcDPS logs passing in the list of files to be processed
08. Parse each log on separate threads and store both datapoints in buckets, the attendeeds based on combat date and the log file that was parsed for storage later on
	Failure: Skip just that file but continue with remaining files. Log that a file has failed. Track the counter of failed files
09. Once all logs from the list are parsed, attempt to insert the attendance and parsed log information into the database in a single call. This allows for rollback if inserts fail
10. Call the Parser to parse the Lieutenant logs passing in the list of files to be processed
11. Parse each log on separate threads and store both datapoints in buckets, the attendeeds based on combat date and the log file that was parsed for storage later on
	Failure: Skip just that file but continue with remaining files. Log that a file has failed. Track the counter of failed files
12. Once all logs from the list are parsed, attempt to insert the attendance and parsed log information into the database in a single call. This allows for rollback if inserts fail
13. Present to the user the success/failure statistics and populate on screen
14. Refresh the underlying data to see if any new logs we had not already obtained have appeared that require processing
