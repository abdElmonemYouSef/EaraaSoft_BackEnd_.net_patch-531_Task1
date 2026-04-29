format specifiers has two main category according to processed data type like int , double , decimal , float , dateAndTime : 
for example for Numerical data type we have : 

1- slandered format 
   grouped in word of   "CDN_FPX" , C for currency , D for decimals  , N for numbers  , F for fixed  , p for percentage , x for hexadecimals 
   syntax : NumercalVariale:D2 => 2123:D6  => 002123 (mostly common for IDs , phone numbers , fixed digits count pattern , .... also on )
2-  custom specifier ( 0 # . , % )
	has mainly 5 different key place holder as follows :


	0 : mandatory specified => mean if there are a number at this specific index (it will be replaced by a 0 ) like wise at phone , However it is not recommended to stor phone      	numbers at numerical value types like long instead String would be more efficient form 	memory wise prospective .  
 	EX : nunbers (0000 0000 000 ) => 0123 4567 891 the leading 0 is placed due to our custom specifer 

	# : optional specifier  => means if there are specific integer value  at this specific  index it will override the optional # , else no replacement will take place 
	EX : 100:#### => 100 NOT 0100
	
	comma : mostly common at large amouts 3 degit pattern base .
	EX : 1000000:##,# => 1,000,000

	dot : mostly common usage as a decimal palcehold for trealing zeros at right hand side 
	EX : 123.3:0.000 =>123.300

	percentage : mostly common when we express a rates 
	EX : 0.06:% => 6% (note : the decemal value is mulitplyed by 100 them % is add )