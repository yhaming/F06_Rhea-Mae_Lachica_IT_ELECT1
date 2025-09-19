import (useState) from="react";


function ShoppingCart{
  return
  <div>
  <h1>ShoppingCart</h1>
  <h3>10 limited edition t-shirt only 100</h3>
  <p>(quantity:{setQuantity}</p>
  <p>Total:{quantity*price}</p>
  
  <button onClick={{()=>(quantity<10) && setQuantity(quantity+1)>+</button>
  <button onclick={()=>(quantity>0) && setQuantity(quantity-1)>-</button>
  <button onClick={()=>{if(quantity>0){alert("checkout successfully")}></button>
  else{
    alert("you don't have any items to order")
  }}})
  </buttom>
  </div>
  export default ShoppingCart;

