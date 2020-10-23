if exist dist rmdir /Q/S dist
mkdir dist
xcopy /S /exclude:exclude-list.txt  %1\*.js dist
call npm run test:es-check
if exist dist rmdir /Q/S dist

